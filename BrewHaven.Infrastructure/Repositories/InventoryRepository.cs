using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Branch inventory and stock movements (Stock In / Stock Out). Archived items are hidden and can't take stock movements.</summary>
public sealed class InventoryRepository
{
    /// <summary>Inventory with stock status, branch, supplier and linked menu item (low-stock items first).</summary>
    public DataTable GetList()
    {
        EnsureSchema();   // Unit / UnitCost / Supplier columns and the StockMovements table
        return Query("""
            SELECT i.InventoryId, i.ItemName AS Item, i.Category, ISNULL(i.Unit, '') AS Unit, i.Quantity, i.ReorderLevel AS [Reorder Level],
                   CASE WHEN i.Quantity <= 0 THEN 'Out of Stock' WHEN i.Quantity <= i.ReorderLevel THEN 'Low Stock' ELSE 'OK' END AS [Stock Status],
                   i.UnitCost AS [Unit Cost], b.BranchName AS Branch, ISNULL(i.Supplier, '') AS Supplier,
                   ISNULL(m.ItemName, '') AS [Menu Item], i.UpdatedAt AS Updated,
                   CASE WHEN i.Quantity <= i.ReorderLevel THEN 1 ELSE 0 END AS Low
            FROM Inventory i
            INNER JOIN Branches b ON b.BranchId = i.BranchId
            LEFT JOIN MenuItems m ON m.MenuItemId = i.MenuItemId
            WHERE i.IsArchived = 0
            ORDER BY Low DESC, i.ItemName
            """);
    }

    public InventoryItem? GetById(int inventoryId)
    {
        DataTable t = Query("""
            SELECT InventoryId, BranchId, MenuItemId, ItemName, Category, Quantity, ReorderLevel, UpdatedAt, Unit, UnitCost, Supplier
            FROM Inventory WHERE InventoryId = @Id AND IsArchived = 0
            """, P("@Id", SqlDbType.Int, inventoryId));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return new InventoryItem
        {
            InventoryId = (int)r["InventoryId"], BranchId = (int)r["BranchId"], MenuItemId = r["MenuItemId"] as int?,
            ItemName = (string)r["ItemName"], Category = (string)r["Category"], Quantity = (int)r["Quantity"], ReorderLevel = (int)r["ReorderLevel"],
            UpdatedAt = (DateTime)r["UpdatedAt"], Unit = r["Unit"] as string, UnitCost = r["UnitCost"] as decimal?, Supplier = r["Supplier"] as string,
        };
    }

    /// <summary>Whether this branch already has another active (not archived) item with the same name.</summary>
    public bool NameExistsInBranch(string itemName, int branchId, int excludeInventoryId) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Inventory WHERE ItemName = @Name AND BranchId = @BranchId AND InventoryId <> @Id AND IsArchived = 0",
            P("@Name", SqlDbType.NVarChar, itemName, 100), P("@BranchId", SqlDbType.Int, branchId), P("@Id", SqlDbType.Int, excludeInventoryId))) > 0;

    /// <summary>Adds an item; a starting quantity above 0 is recorded as a "Starting stock" Stock In movement.</summary>
    public int Insert(InventoryItem item, int? userId)
    {
        using SqlConnection connection = CreateConnection();
        connection.Open();
        using SqlTransaction tx = connection.BeginTransaction();
        int newId = Convert.ToInt32(Scalar(tx, """
            INSERT INTO Inventory (ItemName, Category, Unit, Quantity, ReorderLevel, UnitCost, BranchId, Supplier, MenuItemId)
            OUTPUT INSERTED.InventoryId
            VALUES (@Name, @Category, @Unit, @Quantity, @Reorder, @Cost, @BranchId, @Supplier, @MenuItemId)
            """, [.. Params(item), P("@Quantity", SqlDbType.Int, item.Quantity)]));
        if (item.Quantity > 0)
            Execute(tx, """
                INSERT INTO StockMovements (InventoryId, MovementType, Quantity, Reason, MovementDate, UserId)
                VALUES (@Id, 'In', @Qty, 'Starting stock', CAST(GETDATE() AS date), @UserId)
                """, P("@Id", SqlDbType.Int, newId), P("@Qty", SqlDbType.Int, item.Quantity), P("@UserId", SqlDbType.Int, userId));
        tx.Commit();
        return newId;
    }

    /// <summary>Updates everything except the quantity (that changes through stock movements). Returns false when the item no longer exists.</summary>
    public bool Update(InventoryItem item) => Execute("""
        UPDATE Inventory SET ItemName = @Name, Category = @Category, Unit = @Unit, ReorderLevel = @Reorder, UnitCost = @Cost,
               BranchId = @BranchId, Supplier = @Supplier, MenuItemId = @MenuItemId, UpdatedAt = SYSUTCDATETIME()
        WHERE InventoryId = @Id AND IsArchived = 0
        """, [.. Params(item), P("@Id", SqlDbType.Int, item.InventoryId)]) > 0;

    private static SqlParameter[] Params(InventoryItem i) =>
    [
        P("@Name", SqlDbType.NVarChar, i.ItemName, 100), P("@Category", SqlDbType.NVarChar, i.Category, 40),
        P("@Unit", SqlDbType.NVarChar, i.Unit, 20), P("@Reorder", SqlDbType.Int, i.ReorderLevel),
        P("@Cost", SqlDbType.Decimal, i.UnitCost), P("@BranchId", SqlDbType.Int, i.BranchId),
        P("@Supplier", SqlDbType.NVarChar, i.Supplier, 100), P("@MenuItemId", SqlDbType.Int, i.MenuItemId),
    ];

    /// <summary>
    /// Archives an inventory item (Manager, own branch only). Its stock movement history stays. Returns false when it was
    /// already archived or no longer exists.
    /// </summary>
    public bool Archive(int inventoryId, string? reason)
    {
        UserAccount user = RoleGuard.Require(RoleGuard.Manager);
        int branchId = RoleGuard.OwnBranch(user);
        object? itemBranch = Scalar("SELECT BranchId FROM Inventory WHERE InventoryId = @Id AND IsArchived = 0", P("@Id", SqlDbType.Int, inventoryId));
        if (itemBranch is int b && b != branchId)
            throw new UnauthorizedAccessException("You can only archive inventory items of your own branch.");
        return Execute("""
            UPDATE Inventory SET IsArchived = 1, ArchivedAt = @Now, ArchivedBy = @UserId, ArchiveReason = @Reason
            WHERE InventoryId = @Id AND IsArchived = 0 AND BranchId = @BranchId
            """, [.. ArchiveParams(inventoryId, user.UserId, reason), P("@BranchId", SqlDbType.Int, branchId)]) > 0;
    }

    /// <summary>
    /// Records a Stock In / Stock Out and changes the quantity in one transaction. Stock Out only succeeds while enough is on hand.
    /// Returns null on success, or the quantity on hand when there wasn't enough to take out.
    /// </summary>
    public int? RecordMovement(StockMovement m)
    {
        using SqlConnection connection = CreateConnection();
        connection.Open();
        using SqlTransaction tx = connection.BeginTransaction();
        bool stockIn = m.MovementType == "In";
        int rows = Execute(tx, stockIn
            ? "UPDATE Inventory SET Quantity = Quantity + @Qty, UpdatedAt = SYSUTCDATETIME() WHERE InventoryId = @Id AND IsArchived = 0"
            : "UPDATE Inventory SET Quantity = Quantity - @Qty, UpdatedAt = SYSUTCDATETIME() WHERE InventoryId = @Id AND IsArchived = 0 AND Quantity >= @Qty",
            P("@Qty", SqlDbType.Int, m.Quantity), P("@Id", SqlDbType.Int, m.InventoryId));
        if (rows == 0)
            return Convert.ToInt32(Scalar(tx, "SELECT ISNULL(MAX(Quantity), 0) FROM Inventory WHERE InventoryId = @Id AND IsArchived = 0", P("@Id", SqlDbType.Int, m.InventoryId)));
        Execute(tx, """
            INSERT INTO StockMovements (InventoryId, MovementType, Quantity, Reason, MovementDate, UserId, OrderId)
            VALUES (@Id, @Type, @Qty, @Reason, @Date, @UserId, @OrderId)
            """,
            P("@Id", SqlDbType.Int, m.InventoryId), P("@Type", SqlDbType.NVarChar, m.MovementType, 3), P("@Qty", SqlDbType.Int, m.Quantity),
            P("@Reason", SqlDbType.NVarChar, m.Reason, 200), P("@Date", SqlDbType.Date, m.MovementDate.Date),
            P("@UserId", SqlDbType.Int, m.UserId), P("@OrderId", SqlDbType.Int, m.OrderId));
        tx.Commit();
        return null;
    }
}
