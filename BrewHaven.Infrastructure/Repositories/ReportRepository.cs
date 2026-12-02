using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Read-only reports: Sales / Orders / Customer Feedback / Branch Summary, and View Sales by day, week or month.</summary>
public sealed class ReportRepository
{
    public static readonly string[] ReportTypes = ["Sales", "Orders", "Customer Feedback", "Branch Summary"];

    private const string SalesSql = """
        SELECT CAST(o.OrderDate AS date) AS [Date], b.BranchName AS Branch, COUNT(*) AS Orders,
               SUM(o.Subtotal) AS Subtotal, SUM(o.Discount) AS Discount, SUM(o.Total) AS Sales
        FROM Orders o INNER JOIN Branches b ON b.BranchId = o.BranchId
        WHERE o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId = 0 OR o.BranchId = @BranchId)
        GROUP BY CAST(o.OrderDate AS date), b.BranchName
        ORDER BY [Date], Branch
        """;

    private const string OrdersSql = """
        SELECT o.OrderId AS [Order #], o.OrderDate AS [Date], b.BranchName AS Branch, ISNULL(c.FullName, 'Walk-In') AS Customer,
               u.FullName AS Staff, o.OrderType AS [Type], o.Status,
               (SELECT TOP 1 p.Method FROM Payments p WHERE p.OrderId = o.OrderId ORDER BY p.PaidAt DESC) AS Payment,
               o.Total
        FROM Orders o
        INNER JOIN Branches b ON b.BranchId = o.BranchId
        INNER JOIN Users u ON u.UserId = o.StaffUserId
        LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
        WHERE o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId = 0 OR o.BranchId = @BranchId)
        ORDER BY o.OrderDate DESC
        """;

    private const string FeedbackSql = """
        SELECT f.FeedbackId AS [#], f.DateSubmitted AS [Date], b.BranchName AS Branch, ISNULL(c.FullName, 'Walk-In') AS Customer,
               f.Type, f.Subject, f.Rating, f.Status, f.DateResolved AS Resolved
        FROM Feedback f
        INNER JOIN Branches b ON b.BranchId = f.BranchId
        LEFT JOIN Customers c ON c.CustomerId = f.CustomerId
        WHERE f.DateSubmitted >= @From AND f.DateSubmitted < @To AND (@BranchId = 0 OR f.BranchId = @BranchId)
        ORDER BY f.DateSubmitted DESC
        """;

    private const string BranchSummarySql = """
        SELECT b.BranchName AS Branch, CASE WHEN b.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status,
               ISNULL(m.FullName, '-') AS Manager,
               (SELECT COUNT(*) FROM Orders o WHERE o.BranchId = b.BranchId AND o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To) AS Orders,
               (SELECT ISNULL(SUM(o.Total), 0) FROM Orders o WHERE o.BranchId = b.BranchId AND o.Status IN ('Completed', 'Paid') AND o.OrderDate >= @From AND o.OrderDate < @To) AS Sales,
               (SELECT COUNT(*) FROM Feedback f WHERE f.BranchId = b.BranchId AND f.DateSubmitted >= @From AND f.DateSubmitted < @To) AS Feedback,
               (SELECT COUNT(*) FROM Feedback f WHERE f.BranchId = b.BranchId AND f.IsArchived = 0 AND f.Type = 'Complaint' AND f.Status IN ('Open', 'In Progress')) AS [Open Complaints],
               (SELECT COUNT(*) FROM Users u WHERE u.BranchId = b.BranchId AND u.IsActive = 1 AND u.IsArchived = 0) AS [Active Staff],
               (SELECT COUNT(*) FROM Inventory i WHERE i.BranchId = b.BranchId AND i.IsArchived = 0 AND i.Quantity <= i.ReorderLevel) AS [Low Stock Items]
        FROM Branches b
        LEFT JOIN Users m ON m.UserId = b.ManagerUserId
        WHERE b.IsArchived = 0 AND (@BranchId = 0 OR b.BranchId = @BranchId)
        ORDER BY b.BranchName
        """;

    private static SqlParameter[] RangeParams(int branchId, DateTime from, DateTime toInclusive) =>
    [
        P("@BranchId", SqlDbType.Int, branchId),
        P("@From", SqlDbType.DateTime2, from.Date),
        P("@To", SqlDbType.DateTime2, toInclusive.Date.AddDays(1)),   // inclusive of the To day
    ];

    /// <summary>One of <see cref="ReportTypes"/> for a branch (0 = all) and date range (inclusive).</summary>
    public DataTable GetReport(string reportType, int branchId, DateTime from, DateTime to)
    {
        if (reportType == "Branch Summary") EnsureSchema();   // needs Branches.ManagerUserId
        string sql = reportType switch
        {
            "Orders" => OrdersSql,
            "Customer Feedback" => FeedbackSql,
            "Branch Summary" => BranchSummarySql,
            _ => SalesSql,
        };
        return Query(sql, RangeParams(branchId, from, to));
    }

    // ---- View Sales -------------------------------------------------------------------------------------------

    /// <summary>
    /// Daily = days of the month containing <paramref name="date"/>, Weekly = weeks (Mon-Sun) of that month,
    /// Monthly = months of that year. Returns the range [From, To) and a label like "Days of November 2026".
    /// </summary>
    public static (DateTime From, DateTime To, string Label) SalesRange(string period, DateTime date)
    {
        var monthStart = new DateTime(date.Year, date.Month, 1);
        return period switch
        {
            "Weekly" => (monthStart, monthStart.AddMonths(1), $"Weeks of {monthStart:MMMM yyyy}"),
            "Monthly" => (new DateTime(date.Year, 1, 1), new DateTime(date.Year + 1, 1, 1), $"Months of {date.Year}"),
            _ => (monthStart, monthStart.AddMonths(1), $"Days of {monthStart:MMMM yyyy}"),
        };
    }

    private static string GroupExpression(string period) => period switch
    {
        // Monday of the order's week (DATEDIFF from a known Monday, 1900-01-01, is independent of DATEFIRST)
        "Weekly" => "DATEADD(DAY, -(DATEDIFF(DAY, '19000101', CAST(o.OrderDate AS date)) % 7), CAST(o.OrderDate AS date))",
        "Monthly" => "DATEFROMPARTS(YEAR(o.OrderDate), MONTH(o.OrderDate), 1)",
        _ => "CAST(o.OrderDate AS date)",
    };

    private const string PaidFilter = "o.Status IN ('Paid', 'Completed') AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId = 0 OR o.BranchId = @BranchId)";

    private static SqlParameter[] SalesParams(DateTime from, DateTime to, int branchId) =>
        [P("@From", SqlDbType.DateTime2, from), P("@To", SqlDbType.DateTime2, to), P("@BranchId", SqlDbType.Int, branchId)];

    /// <summary>Paid / completed sales per day, week or month: orders, gross, discounts and net.</summary>
    public DataTable GetSalesByPeriod(string period, DateTime from, DateTime to, int branchId)
    {
        string group = GroupExpression(period);
        return Query($"""
            SELECT {group} AS Period, COUNT(*) AS Orders, SUM(o.Subtotal) AS [Gross Sales],
                   SUM(o.Discount) AS [Discounts Applied], SUM(o.Total) AS [Net Sales]
            FROM Orders o WHERE {PaidFilter}
            GROUP BY {group} ORDER BY Period
            """, SalesParams(from, to, branchId));
    }

    /// <summary>Top 10 items by quantity sold.</summary>
    public DataTable GetTopItems(DateTime from, DateTime to, int branchId) => Query($"""
        SELECT TOP 10 mi.ItemName AS Item, mi.Category, SUM(oi.Quantity) AS [Qty Sold], SUM(oi.LineTotal) AS Sales
        FROM OrderItems oi INNER JOIN Orders o ON o.OrderId = oi.OrderId INNER JOIN MenuItems mi ON mi.MenuItemId = oi.MenuItemId
        WHERE {PaidFilter}
        GROUP BY mi.ItemName, mi.Category ORDER BY [Qty Sold] DESC, Sales DESC
        """, SalesParams(from, to, branchId));

    /// <summary>Promos used as order discounts and points redemptions, most used first.</summary>
    public DataTable GetPromoUsage(DateTime from, DateTime to, int branchId) => Query($"""
        SELECT p.PromotionName AS Promo, 'Order discount' AS [Used As], COUNT(*) AS Uses, SUM(o.Discount) AS [Discount Given]
        FROM Orders o INNER JOIN Promotions p ON p.PromotionId = o.PromotionId
        WHERE {PaidFilter}
        GROUP BY p.PromotionName
        UNION ALL
        SELECT COALESCE(p.PromotionName, r.RewardName), 'Points redemption', COUNT(*), SUM(ISNULL(r.DiscountValue, 0))
        FROM RewardRedemptions rr
        LEFT JOIN Rewards r ON r.RewardId = rr.RewardId
        LEFT JOIN Promotions p ON p.PromotionId = rr.PromotionId
        WHERE rr.RedeemedAt >= @From AND rr.RedeemedAt < @To
          AND (@BranchId = 0 OR rr.OrderId IN (SELECT OrderId FROM Orders WHERE BranchId = @BranchId))
        GROUP BY COALESCE(p.PromotionName, r.RewardName)
        ORDER BY Uses DESC
        """, SalesParams(from, to, branchId));
}
