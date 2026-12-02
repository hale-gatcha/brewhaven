using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Walk-in customers: registration, quick entry, history and lookups for Place Order.</summary>
public sealed class CustomerRepository
{
    // ---- Lists ------------------------------------------------------------------------------------------------

    /// <summary>Active customers, newest first (Customer Registration grid).</summary>
    public DataTable GetList()
    {
        EnsureSchema();   // CustomerCode / Birthdate / Notes / CreatedAt columns
        return Query("""
            SELECT CustomerId, ISNULL(CustomerCode, '') AS Code, FullName AS [Full Name], ISNULL(ContactNumber, '') AS Contact,
                   ISNULL(Email, '') AS Email, Birthdate, LoyaltyPoints AS Points, CreatedAt AS Registered
            FROM Customers WHERE IsActive = 1 AND IsArchived = 0
            ORDER BY CreatedAt DESC, FullName
            """);
    }

    /// <summary>The 50 most recently recorded active customers (Record Customer Information).</summary>
    public DataTable GetRecent()
    {
        EnsureSchema();
        return Query("""
            SELECT TOP 50 CustomerId, ISNULL(CustomerCode, '') AS Code, FullName AS Name, ISNULL(ContactNumber, '') AS Contact,
                   ISNULL(Email, '') AS Email, CreatedAt AS Recorded
            FROM Customers WHERE IsActive = 1 AND IsArchived = 0 ORDER BY CreatedAt DESC, CustomerId DESC
            """);
    }

    /// <summary>All not archived customers for the history picker (name, contact, email).</summary>
    public DataTable GetPickerList() =>
        Query("SELECT CustomerId, FullName, ISNULL(ContactNumber, '') AS ContactNumber, ISNULL(Email, '') AS Email FROM Customers WHERE IsArchived = 0 ORDER BY FullName");

    // ---- One customer -------------------------------------------------------------------------------------------

    public Customer? GetById(int customerId)
    {
        DataTable t = Query("""
            SELECT CustomerId, FullName, ContactNumber, Email, LoyaltyPoints, IsActive, CustomerCode, Birthdate, Notes, CreatedAt
            FROM Customers WHERE CustomerId = @Id AND IsArchived = 0
            """, P("@Id", SqlDbType.Int, customerId));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return new Customer
        {
            CustomerId = (int)r["CustomerId"], FullName = (string)r["FullName"], ContactNumber = r["ContactNumber"] as string,
            Email = r["Email"] as string, LoyaltyPoints = (int)r["LoyaltyPoints"], IsActive = (bool)r["IsActive"],
            CustomerCode = r["CustomerCode"] as string, Birthdate = r["Birthdate"] as DateTime?, Notes = r["Notes"] as string,
            CreatedAt = (DateTime)r["CreatedAt"],
        };
    }

    /// <summary>Other active (not archived) customers (not <paramref name="excludeId"/>) that already use this contact number or email.</summary>
    public List<CustomerConflict> FindConflicts(string contact, string? email, int excludeId)
    {
        DataTable t = Query("""
            SELECT CustomerId, FullName, ISNULL(CustomerCode, '') AS Code,
                   CASE WHEN ContactNumber = @Contact THEN 1 ELSE 0 END AS SameContact,
                   CASE WHEN @Email IS NOT NULL AND Email = @Email THEN 1 ELSE 0 END AS SameEmail
            FROM Customers
            WHERE CustomerId <> @Id AND IsArchived = 0 AND (ContactNumber = @Contact OR (@Email IS NOT NULL AND Email = @Email))
            """,
            P("@Contact", SqlDbType.NVarChar, contact, 11), P("@Email", SqlDbType.NVarChar, email, 254), P("@Id", SqlDbType.Int, excludeId));
        return t.Rows.Cast<DataRow>()
            .Select(r => new CustomerConflict((int)r["CustomerId"], (string)r["FullName"], (string)r["Code"], (int)r["SameContact"] == 1, (int)r["SameEmail"] == 1))
            .ToList();
    }

    /// <summary>Inserts a customer with 0 loyalty points and an auto-generated code (BH-00001). Returns the new id.</summary>
    public int Insert(Customer c) => Convert.ToInt32(Scalar("""
        DECLARE @NewId INT;
        INSERT INTO Customers (FullName, ContactNumber, Email, Birthdate, Notes, LoyaltyPoints, IsActive)
        VALUES (@Name, @Contact, @Email, @Birthdate, @Notes, 0, 1);
        SET @NewId = SCOPE_IDENTITY();
        UPDATE Customers SET CustomerCode = 'BH-' + RIGHT('00000' + CAST(@NewId AS varchar(10)), 5) WHERE CustomerId = @NewId;
        SELECT @NewId;
        """, Params(c)));

    /// <summary>Returns false when the customer no longer exists.</summary>
    public bool Update(Customer c) => Execute("""
        UPDATE Customers SET FullName = @Name, ContactNumber = @Contact, Email = @Email, Birthdate = @Birthdate, Notes = @Notes
        WHERE CustomerId = @Id AND IsArchived = 0
        """, [.. Params(c), P("@Id", SqlDbType.Int, c.CustomerId)]) > 0;

    /// <summary>Updates only name / contact / email (Record Customer Information). A blank email keeps the existing one.</summary>
    public bool UpdateBasic(int customerId, string name, string contact, string? email) => Execute(
        "UPDATE Customers SET FullName = @Name, ContactNumber = @Contact, Email = COALESCE(@Email, Email) WHERE CustomerId = @Id AND IsArchived = 0",
        P("@Name", SqlDbType.NVarChar, name, 100), P("@Contact", SqlDbType.NVarChar, contact, 11),
        P("@Email", SqlDbType.NVarChar, email, 254), P("@Id", SqlDbType.Int, customerId)) > 0;

    /// <summary>
    /// Archives a customer (Staff / Manager). Their orders, feedback, redemptions and preferences stay, and old orders still
    /// show their name. Returns false when the customer was already archived or no longer exists.
    /// </summary>
    public bool Archive(int customerId, string? reason)
    {
        UserAccount user = RoleGuard.Require(RoleGuard.Staff, RoleGuard.Manager);
        return Execute("""
            UPDATE Customers SET IsArchived = 1, ArchivedAt = @Now, ArchivedBy = @UserId, ArchiveReason = @Reason
            WHERE CustomerId = @Id AND IsArchived = 0
            """, ArchiveParams(customerId, user.UserId, reason)) > 0;
    }

    private static SqlParameter[] Params(Customer c) =>
    [
        P("@Name", SqlDbType.NVarChar, c.FullName, 100),
        P("@Contact", SqlDbType.NVarChar, c.ContactNumber, 11),
        P("@Email", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(c.Email) ? null : c.Email, 254),
        P("@Birthdate", SqlDbType.Date, c.Birthdate),
        P("@Notes", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(c.Notes) ? null : c.Notes, 500)
    ];

    // ---- History (View Customer History) --------------------------------------------------------------------------

    /// <summary>Top 3 items the customer orders most (excluding cancelled orders).</summary>
    public DataTable GetFavoriteItems(int customerId) => Query("""
        SELECT TOP 3 mi.ItemName, SUM(oi.Quantity) AS Qty
        FROM OrderItems oi INNER JOIN Orders o ON o.OrderId = oi.OrderId INNER JOIN MenuItems mi ON mi.MenuItemId = oi.MenuItemId
        WHERE o.CustomerId = @Id AND o.Status <> 'Cancelled'
        GROUP BY mi.ItemName ORDER BY Qty DESC
        """, P("@Id", SqlDbType.Int, customerId));

    /// <summary>The customer's latest saved preference (item name, order type, notes), or null.</summary>
    public (string? ItemName, string? OrderType, string? Notes)? GetSavedPreference(int customerId)
    {
        DataTable t = Query("""
            SELECT TOP 1 m.ItemName, p.PreferredOrderType, p.Notes
            FROM CustomerPreferences p LEFT JOIN MenuItems m ON m.MenuItemId = p.PreferredMenuItemId
            WHERE p.CustomerId = @Id ORDER BY p.PreferenceId DESC
            """, P("@Id", SqlDbType.Int, customerId));
        if (t.Rows.Count == 0) return null;
        DataRow r = t.Rows[0];
        return (r["ItemName"] as string, r["PreferredOrderType"] as string, r["Notes"] as string);
    }

    /// <summary>The order type the customer uses most, or null.</summary>
    public string? GetUsualOrderType(int customerId) => Scalar("""
        SELECT TOP 1 OrderType FROM Orders WHERE CustomerId = @Id AND Status <> 'Cancelled'
        GROUP BY OrderType ORDER BY COUNT(*) DESC
        """, P("@Id", SqlDbType.Int, customerId)) as string;

    /// <summary>The customer's orders with their items, total, payment method and status, newest first.</summary>
    public DataTable GetOrderHistory(int customerId) => Query("""
        SELECT o.OrderId AS [Order No], o.OrderDate AS [Date], b.BranchName AS Branch, o.OrderType AS [Order Type],
               ISNULL(STRING_AGG(mi.ItemName + ' x' + CAST(oi.Quantity AS nvarchar(10)), ', '), '') AS Items,
               o.Total,
               ISNULL((SELECT TOP 1 p.Method FROM Payments p WHERE p.OrderId = o.OrderId ORDER BY p.PaidAt DESC), '-') AS [Payment Method],
               o.Status
        FROM Orders o
        INNER JOIN Branches b ON b.BranchId = o.BranchId
        LEFT JOIN OrderItems oi ON oi.OrderId = o.OrderId
        LEFT JOIN MenuItems mi ON mi.MenuItemId = oi.MenuItemId
        WHERE o.CustomerId = @Id
        GROUP BY o.OrderId, o.OrderDate, b.BranchName, o.OrderType, o.Total, o.Status
        ORDER BY o.OrderDate DESC
        """, P("@Id", SqlDbType.Int, customerId));
}
