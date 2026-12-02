using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Inventory, Stock In / Stock Out, on top of <see cref="InventoryRepository"/>.</summary>
public sealed class InventoryService
{
    private readonly InventoryRepository inventory = new();
    private readonly BranchRepository branches = new();
    private readonly MenuItemRepository menu = new();

    public DataTable GetList() => inventory.GetList();
    public InventoryItem? Get(int inventoryId) => inventory.GetById(inventoryId);
    public DataTable GetBranchOptions(int? currentBranchId) => branches.GetLookup(activeOnly: true, includeId: currentBranchId);
    public DataTable GetMenuItemOptions() => menu.GetLookup();
    public List<string> GetCategorySuggestions() => menu.GetAllCategories();
    public bool NameExistsInBranch(string name, int branchId, int excludeInventoryId) => inventory.NameExistsInBranch(name, branchId, excludeInventoryId);

    /// <summary>Creates (InventoryId 0) or updates an item. Returns false when the item no longer exists.</summary>
    public bool Save(InventoryItem item)
    {
        if (item.InventoryId == 0) { inventory.Insert(item, Session.CurrentUser?.UserId); return true; }
        return inventory.Update(item);
    }

    /// <summary>Archives an item of the Manager's own branch (stock history stays). Returns false when it was already archived.</summary>
    public bool Archive(int inventoryId, string? reason)
    {
        InventoryItem? item = inventory.GetById(inventoryId);
        bool archived = inventory.Archive(inventoryId, reason);
        if (archived)
            ActivityLogger.Log(ActivityLogger.Archived(ArchiveRules.Inventory),
                $"Inventory item archived: {item?.ItemName ?? "#" + inventoryId}{BranchService.ReasonSuffix(reason)}", item?.BranchId);
        return archived;
    }

    /// <summary>Stock In / Stock Out by the signed-in user. Returns null on success, or the quantity on hand when there wasn't enough.</summary>
    public int? MoveStock(int inventoryId, bool stockIn, int quantity, string reason, DateTime date) => inventory.RecordMovement(new StockMovement
    {
        InventoryId = inventoryId, MovementType = stockIn ? "In" : "Out", Quantity = quantity, Reason = reason, MovementDate = date,
        UserId = Session.CurrentUser?.UserId,
    });
}
