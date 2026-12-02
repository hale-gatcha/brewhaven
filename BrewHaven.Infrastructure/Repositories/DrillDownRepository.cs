using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>
/// Read-only record lists behind KPI cards and chart elements (shown in the DrillDownDialog). Each method names the roles
/// allowed to call it; Manager and Staff are always limited to their own branch.
/// </summary>
public sealed class DrillDownRepository
{
    private const string PaidStatuses = "('Completed', 'Paid')";
    private const string SA = RoleGuard.SuperAdmin, AD = RoleGuard.Admin, MG = RoleGuard.Manager, ST = RoleGuard.Staff;

    private static SqlParameter Range(string name, DateTime value) => P(name, SqlDbType.DateTime2, value);

    /// <summary>Super Admin: every branch with its manager, staff count and status.</summary>
    public DataTable GetBranches()
    {
        RoleGuard.Require(SA);
        return Query("""
            SELECT b.BranchName AS Branch, ISNULL(b.Address, '-') AS Address, ISNULL(b.ContactNumber, '-') AS Contact,
                   ISNULL(m.FullName, '-') AS Manager,
                   (SELECT COUNT(*) FROM Users u WHERE u.BranchId = b.BranchId AND u.IsActive = 1 AND u.IsArchived = 0) AS [Active Users],
                   CASE WHEN b.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status, b.CreatedAt AS Added
            FROM Branches b LEFT JOIN Users m ON m.UserId = b.ManagerUserId
            WHERE b.IsArchived = 0
            ORDER BY b.IsActive DESC, b.BranchName
            """);
    }

    /// <summary>Super Admin: paid sales per day and branch in a range.</summary>
    public DataTable GetSalesByBranchAndDay(DateTime from, DateTime toExclusive)
    {
        RoleGuard.Require(SA);
        return Query($"""
            SELECT CAST(o.OrderDate AS date) AS [Date], b.BranchName AS Branch, COUNT(*) AS Orders, SUM(o.Total) AS Sales
            FROM Orders o INNER JOIN Branches b ON b.BranchId = o.BranchId
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
            GROUP BY CAST(o.OrderDate AS date), b.BranchName
            ORDER BY [Date] DESC, Sales DESC
            """, Range("@From", from), Range("@To", toExclusive));
    }

    /// <summary>Admin: every active customer (shop-wide).</summary>
    public DataTable GetCustomers()
    {
        RoleGuard.Require(AD);
        return Query($"""
            SELECT ISNULL(c.CustomerCode, '-') AS Code, c.FullName AS Customer, ISNULL(c.ContactNumber, '-') AS Contact,
                   ISNULL(c.Email, '-') AS Email, c.LoyaltyPoints AS Points,
                   (SELECT COUNT(*) FROM Orders o WHERE o.CustomerId = c.CustomerId AND o.Status IN {PaidStatuses}) AS Orders,
                   DATEADD(MINUTE, DATEDIFF(MINUTE, SYSUTCDATETIME(), SYSDATETIME()), c.CreatedAt) AS Registered
            FROM Customers c WHERE c.IsActive = 1 AND c.IsArchived = 0
            ORDER BY c.FullName
            """);
    }

    /// <summary>
    /// Paid orders in a range. Optional narrowing: weekday (0 = Monday), hour of day, branch (Admin / Super Admin only;
    /// Manager / Staff are always their own branch) and a menu item.
    /// </summary>
    public DataTable GetOrders(DateTime from, DateTime toExclusive, int? dayIndex = null, int? hour = null, int? branchId = null, int? menuItemId = null)
    {
        UserAccount user = RoleGuard.Require(SA, AD, MG, ST);
        return Query($"""
            SELECT o.OrderId AS [Order #], o.OrderDate AS [Date], b.BranchName AS Branch, ISNULL(c.FullName, 'Walk-In') AS Customer,
                   o.OrderType AS [Type], u.FullName AS Staff,
                   (SELECT TOP 1 p.Method FROM Payments p WHERE p.OrderId = o.OrderId ORDER BY p.PaidAt DESC) AS Payment,
                   (SELECT SUM(oi.Quantity) FROM OrderItems oi WHERE oi.OrderId = o.OrderId) AS Items, o.Total
            FROM Orders o
            INNER JOIN Branches b ON b.BranchId = o.BranchId
            INNER JOIN Users u ON u.UserId = o.StaffUserId
            LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
              AND (@BranchId IS NULL OR o.BranchId = @BranchId)
              AND (@DayIndex IS NULL OR DATEDIFF(DAY, '19000101', o.OrderDate) % 7 = @DayIndex)
              AND (@Hour IS NULL OR DATEPART(HOUR, o.OrderDate) = @Hour)
              AND (@MenuItemId IS NULL OR EXISTS (SELECT 1 FROM OrderItems oi WHERE oi.OrderId = o.OrderId AND oi.MenuItemId = @MenuItemId))
            ORDER BY o.OrderDate DESC
            """,
            Range("@From", from), Range("@To", toExclusive), P("@BranchId", SqlDbType.Int, RoleGuard.ScopeBranch(user, branchId)),
            P("@DayIndex", SqlDbType.Int, dayIndex), P("@Hour", SqlDbType.Int, hour), P("@MenuItemId", SqlDbType.Int, menuItemId));
    }

    /// <summary>Staff / Manager: payments in a range for their branch, grouped by method.</summary>
    public DataTable GetPaymentsByMethod(DateTime from, DateTime toExclusive)
    {
        UserAccount user = RoleGuard.Require(ST, MG);
        return Query($"""
            SELECT p.Method, COUNT(*) AS Payments, SUM(o.Total) AS Amount, SUM(p.AmountPaid) AS Tendered, SUM(p.ChangeAmount) AS [Change Given]
            FROM Payments p INNER JOIN Orders o ON o.OrderId = p.OrderId
            WHERE o.Status IN {PaidStatuses} AND p.PaidAt >= @From AND p.PaidAt < @To AND o.BranchId = @BranchId
            GROUP BY p.Method
            ORDER BY Amount DESC
            """, Range("@From", from), Range("@To", toExclusive), P("@BranchId", SqlDbType.Int, RoleGuard.ScopeBranch(user, null)));
    }

    /// <summary>
    /// Concerns (non-archived). Optional: Type, rating band (Positive 4-5 / Neutral 3 / Negative 1-2, Feedback type only),
    /// Category, date range and branch (Admin / Super Admin only).
    /// </summary>
    public DataTable GetConcerns(string? type = null, string? ratingBand = null, string? category = null,
        DateTime? from = null, DateTime? toExclusive = null, int? branchId = null)
    {
        UserAccount user = RoleGuard.Require(SA, AD, MG);
        (int? min, int? max) = ratingBand switch { "Positive" => (4, 5), "Neutral" => (3, 3), "Negative" => (1, 2), _ => ((int?)null, (int?)null) };
        if (min is not null) type = "Feedback";
        return Query("""
            SELECT f.DateSubmitted AS [Date], b.BranchName AS Branch, f.Type, f.Category, f.Subject,
                   COALESCE(c.FullName, f.GuestName, 'Walk-In') AS Customer, f.Rating, f.Status
            FROM Feedback f
            INNER JOIN Branches b ON b.BranchId = f.BranchId
            LEFT JOIN Customers c ON c.CustomerId = f.CustomerId
            WHERE f.IsArchived = 0 AND (@Type IS NULL OR f.Type = @Type) AND (@Category IS NULL OR f.Category = @Category)
              AND (@Min IS NULL OR f.Rating BETWEEN @Min AND @Max)
              AND (@From IS NULL OR f.DateSubmitted >= @From) AND (@To IS NULL OR f.DateSubmitted < @To)
              AND (@BranchId IS NULL OR f.BranchId = @BranchId)
            ORDER BY f.DateSubmitted DESC
            """,
            P("@Type", SqlDbType.NVarChar, type, 12), P("@Category", SqlDbType.NVarChar, category, 30),
            P("@Min", SqlDbType.Int, min), P("@Max", SqlDbType.Int, max),
            P("@From", SqlDbType.DateTime2, from), P("@To", SqlDbType.DateTime2, toExclusive),
            P("@BranchId", SqlDbType.Int, RoleGuard.ScopeBranch(user, branchId)));
    }

    /// <summary>Admin / Manager: the order lines of one menu item in a range.</summary>
    public DataTable GetItemSales(int menuItemId, DateTime from, DateTime toExclusive, int? branchId)
    {
        UserAccount user = RoleGuard.Require(AD, MG);
        return Query($"""
            SELECT o.OrderId AS [Order #], o.OrderDate AS [Date], b.BranchName AS Branch, ISNULL(c.FullName, 'Walk-In') AS Customer,
                   m.ItemName AS Item, ISNULL(oi.Size, '-') AS Size, oi.Quantity AS Qty, oi.UnitPrice AS [Unit Price], oi.LineTotal AS [Line Total]
            FROM OrderItems oi
            INNER JOIN Orders o ON o.OrderId = oi.OrderId
            INNER JOIN MenuItems m ON m.MenuItemId = oi.MenuItemId
            INNER JOIN Branches b ON b.BranchId = o.BranchId
            LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
            WHERE oi.MenuItemId = @MenuItemId AND o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
              AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            ORDER BY o.OrderDate DESC
            """,
            P("@MenuItemId", SqlDbType.Int, menuItemId), Range("@From", from), Range("@To", toExclusive),
            P("@BranchId", SqlDbType.Int, RoleGuard.ScopeBranch(user, branchId)));
    }

    /// <summary>Admin / Manager: the customers behind one Customer Retention bar. <paramref name="bucketStart"/> is the true week / month start (decides New vs Returning); [from, toExclusive) is the part of it inside the chosen range.</summary>
    public DataTable GetRetentionCustomers(DateTime bucketStart, DateTime from, DateTime toExclusive, int? branchId)
    {
        UserAccount user = RoleGuard.Require(AD, MG);
        return Query($"""
            WITH Visits AS (
                SELECT o.CustomerId, COUNT(*) AS Orders, SUM(o.Total) AS Spent, MAX(o.OrderDate) AS LastOrder
                FROM Orders o
                WHERE o.CustomerId IS NOT NULL AND o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
                  AND (@BranchId IS NULL OR o.BranchId = @BranchId)
                GROUP BY o.CustomerId
            ), Firsts AS (
                SELECT o.CustomerId, MIN(o.OrderDate) AS FirstOrder FROM Orders o
                WHERE o.CustomerId IS NOT NULL AND o.Status IN {PaidStatuses} GROUP BY o.CustomerId
            )
            SELECT CASE WHEN fi.FirstOrder < @BucketStart THEN 'Returning' ELSE 'New' END AS [Type],
                   ISNULL(c.CustomerCode, '-') AS Code, c.FullName AS Customer, fi.FirstOrder AS [First Order Ever],
                   v.Orders AS [Orders In Period], v.Spent AS [Spent In Period], v.LastOrder AS [Last Order]
            FROM Visits v INNER JOIN Firsts fi ON fi.CustomerId = v.CustomerId INNER JOIN Customers c ON c.CustomerId = v.CustomerId
            ORDER BY [Type], c.FullName
            """,
            Range("@From", from), Range("@To", toExclusive), Range("@BucketStart", bucketStart),
            P("@BranchId", SqlDbType.Int, RoleGuard.ScopeBranch(user, branchId)));
    }
}
