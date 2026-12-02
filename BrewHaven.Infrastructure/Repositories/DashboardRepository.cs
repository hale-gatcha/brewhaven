using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>A dashboard widget's query failed. The dashboard shows "Unable to load" in that widget only.</summary>
public sealed class DashboardDataException(string widget, Exception inner) : Exception($"Unable to load {widget}.", inner)
{
    public string Widget { get; } = widget;
}

/// <summary>
/// Read-only queries behind the four role dashboards. One method per widget, parameterized SQL only.
/// Scope comes from <see cref="Session"/>: Super Admin and Admin see all branches; Manager and Staff only their own branch.
/// Dates: Orders, Feedback, Branches and ActivityLog store local time; Users.CreatedAt and Customers.CreatedAt store UTC
/// (SYSUTCDATETIME defaults), so those two get UTC ranges.
/// </summary>
public sealed class DashboardRepository
{
    private const string PaidStatuses = "('Completed', 'Paid')";

    /// <summary>null = all branches (Super Admin / Admin); otherwise the signed-in Manager's or Staff's branch (0 when none is set: no rows).</summary>
    public static int? BranchScope
    {
        get
        {
            UserAccount? user = Session.CurrentUser;
            return user?.RoleName is "Manager" or "Staff" ? user.BranchId ?? 0 : null;
        }
    }

    private static SqlParameter BranchParam() => P("@BranchId", SqlDbType.Int, BranchScope);

    /// <summary>Runs a widget query; any database error becomes a <see cref="DashboardDataException"/> for that widget.</summary>
    private static T Run<T>(string widget, Func<T> query)
    {
        try { return query(); }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or InvalidCastException or DataException)
        {
            throw new DashboardDataException(widget, ex);
        }
    }

    private static DataRow FirstRow(string sql, params SqlParameter[] parameters) => Query(sql, parameters).Rows[0];
    private static decimal Dec(object? value) => value is null or DBNull ? 0m : Convert.ToDecimal(value);
    private static int Int(object? value) => value is null or DBNull ? 0 : Convert.ToInt32(value);
    private static string? Str(object? value) => value is null or DBNull ? null : Convert.ToString(value);

    private static SqlParameter[] RangeParams(DateRange current, DateRange previous, bool utc = false) =>
    [
        P("@CurFrom", SqlDbType.DateTime2, utc ? current.From.ToUniversalTime() : current.From),
        P("@CurTo", SqlDbType.DateTime2, utc ? current.To.ToUniversalTime() : current.To),
        P("@PrevFrom", SqlDbType.DateTime2, utc ? previous.From.ToUniversalTime() : previous.From),
        P("@PrevTo", SqlDbType.DateTime2, utc ? previous.To.ToUniversalTime() : previous.To),
    ];

    // ================================================================================================
    // Shared: sales and orders (Super Admin: all branches, Manager / Staff: own branch)
    // ================================================================================================

    /// <summary>Total paid sales in the current and previous range.</summary>
    public StatResult GetSalesTotal(DateRange current, DateRange previous) => Run("sales", () =>
    {
        DataRow r = FirstRow($"""
            SELECT ISNULL(SUM(CASE WHEN o.OrderDate >= @CurFrom AND o.OrderDate < @CurTo THEN o.Total END), 0) AS Cur,
                   ISNULL(SUM(CASE WHEN o.OrderDate >= @PrevFrom AND o.OrderDate < @PrevTo THEN o.Total END), 0) AS Prev
            FROM Orders o
            WHERE o.Status IN {PaidStatuses} AND (@BranchId IS NULL OR o.BranchId = @BranchId)
              AND ((o.OrderDate >= @CurFrom AND o.OrderDate < @CurTo) OR (o.OrderDate >= @PrevFrom AND o.OrderDate < @PrevTo))
            """, [.. RangeParams(current, previous), BranchParam()]);
        return new StatResult(Dec(r["Cur"]), Dec(r["Prev"]));
    });

    /// <summary>Number of paid orders in the current and previous range.</summary>
    public StatResult GetOrderCount(DateRange current, DateRange previous) => Run("orders", () =>
    {
        DataRow r = FirstRow($"""
            SELECT ISNULL(SUM(CASE WHEN o.OrderDate >= @CurFrom AND o.OrderDate < @CurTo THEN 1 ELSE 0 END), 0) AS Cur,
                   ISNULL(SUM(CASE WHEN o.OrderDate >= @PrevFrom AND o.OrderDate < @PrevTo THEN 1 ELSE 0 END), 0) AS Prev
            FROM Orders o
            WHERE o.Status IN {PaidStatuses} AND (@BranchId IS NULL OR o.BranchId = @BranchId)
              AND ((o.OrderDate >= @CurFrom AND o.OrderDate < @CurTo) OR (o.OrderDate >= @PrevFrom AND o.OrderDate < @PrevTo))
            """, [.. RangeParams(current, previous), BranchParam()]);
        return new StatResult(Dec(r["Cur"]), Dec(r["Prev"]));
    });

    /// <summary>
    /// Paid sales per weekday (Monday first) for two ranges. DATEDIFF from 1900-01-01 (a Monday) % 7 gives 0 = Monday
    /// whatever SET DATEFIRST is. With <paramref name="hideFutureDays"/>, days of the current range after today are null.
    /// </summary>
    public WeeklySeries GetSalesByWeekday(DateRange current, DateRange previous, bool hideFutureDays) => Run("the sales chart", () =>
    {
        DataTable t = Query($"""
            SELECT DATEDIFF(day, '19000101', o.OrderDate) % 7 AS DayIndex,
                   ISNULL(SUM(CASE WHEN o.OrderDate >= @CurFrom AND o.OrderDate < @CurTo THEN o.Total END), 0) AS Cur,
                   ISNULL(SUM(CASE WHEN o.OrderDate >= @PrevFrom AND o.OrderDate < @PrevTo THEN o.Total END), 0) AS Prev
            FROM Orders o
            WHERE o.Status IN {PaidStatuses} AND (@BranchId IS NULL OR o.BranchId = @BranchId)
              AND ((o.OrderDate >= @CurFrom AND o.OrderDate < @CurTo) OR (o.OrderDate >= @PrevFrom AND o.OrderDate < @PrevTo))
            GROUP BY DATEDIFF(day, '19000101', o.OrderDate) % 7
            """, [.. RangeParams(current, previous), BranchParam()]);
        var cur = new decimal?[7]; var prev = new decimal?[7];
        for (int i = 0; i < 7; i++) { cur[i] = 0; prev[i] = 0; }
        foreach (DataRow r in t.Rows)
        {
            int day = Int(r["DayIndex"]);
            if (day is < 0 or > 6) continue;
            cur[day] = Dec(r["Cur"]); prev[day] = Dec(r["Prev"]);
        }
        if (hideFutureDays)
        {
            int todayIndex = TrendCalculator.MondayIndex(DateTime.Today);
            for (int i = todayIndex + 1; i < 7; i++) cur[i] = null;
        }
        return new WeeklySeries(cur, prev);
    });

    // ================================================================================================
    // Super Admin
    // ================================================================================================

    /// <summary>Active users now vs active users that already existed at the start of the month.</summary>
    public StatResult GetTotalUsers(DateTime monthStart) => Run("users", () =>
    {
        DataRow r = FirstRow("""
            SELECT COUNT(*) AS Cur, ISNULL(SUM(CASE WHEN CreatedAt < @MonthStartUtc THEN 1 ELSE 0 END), 0) AS Prev
            FROM Users WHERE IsActive = 1 AND IsArchived = 0
            """, P("@MonthStartUtc", SqlDbType.DateTime2, monthStart.ToUniversalTime()));
        return new StatResult(Int(r["Cur"]), Int(r["Prev"]));
    });

    /// <summary>Active branches now vs at the start of the month (branches created before Branches.CreatedAt existed count as old).</summary>
    public StatResult GetBranchCount(DateTime monthStart) => Run("branches", () =>
    {
        DataRow r = FirstRow("""
            SELECT COUNT(*) AS Cur, ISNULL(SUM(CASE WHEN CreatedAt IS NULL OR CreatedAt < @MonthStart THEN 1 ELSE 0 END), 0) AS Prev
            FROM Branches WHERE IsActive = 1 AND IsArchived = 0
            """, P("@MonthStart", SqlDbType.DateTime2, monthStart));
        return new StatResult(Int(r["Cur"]), Int(r["Prev"]));
    });

    public IReadOnlyList<ActivityEntry> GetRecentActivities(int top) => Run("recent activities", () =>
        ReadActivities(Query("""
            SELECT TOP (@Top) a.Id, a.ActivityType, a.Description, u.FullName AS UserName, b.BranchName, a.CreatedAt
            FROM ActivityLog a
            LEFT JOIN Users u ON u.UserId = a.UserId
            LEFT JOIN Branches b ON b.BranchId = a.BranchId
            ORDER BY a.CreatedAt DESC, a.Id DESC
            """, P("@Top", SqlDbType.Int, top))));

    /// <summary>Bell (Super Admin): today's activities, newest first.</summary>
    public CountedList<ActivityEntry> GetActivitiesToday(int top) => Run("today's activities", () =>
    {
        DataTable t = Query("""
            SELECT TOP (@Top) a.Id, a.ActivityType, a.Description, u.FullName AS UserName, b.BranchName, a.CreatedAt,
                   COUNT(*) OVER () AS TotalCount
            FROM ActivityLog a
            LEFT JOIN Users u ON u.UserId = a.UserId
            LEFT JOIN Branches b ON b.BranchId = a.BranchId
            WHERE a.CreatedAt >= @From AND a.CreatedAt < @To
            ORDER BY a.CreatedAt DESC, a.Id DESC
            """, P("@Top", SqlDbType.Int, top), P("@From", SqlDbType.DateTime2, DateTime.Today),
            P("@To", SqlDbType.DateTime2, DateTime.Today.AddDays(1)));
        return new CountedList<ActivityEntry>(t.Rows.Count == 0 ? 0 : Int(t.Rows[0]["TotalCount"]), ReadActivities(t));
    });

    private static List<ActivityEntry> ReadActivities(DataTable t) => t.Rows.Cast<DataRow>().Select(r => new ActivityEntry(
        Int(r["Id"]), Str(r["ActivityType"]) ?? "", Str(r["Description"]) ?? "", Str(r["UserName"]), Str(r["BranchName"]),
        (DateTime)r["CreatedAt"])).ToList();

    // ================================================================================================
    // Admin (and Super Admin's Feedback card)
    // ================================================================================================

    /// <summary>Active customers now vs at the start of the month. Customers are shop-wide (the table has no branch).</summary>
    public StatResult GetTotalCustomers(DateTime monthStart) => Run("customers", () =>
    {
        DataRow r = FirstRow("""
            SELECT COUNT(*) AS Cur, ISNULL(SUM(CASE WHEN CreatedAt < @MonthStartUtc THEN 1 ELSE 0 END), 0) AS Prev
            FROM Customers WHERE IsActive = 1 AND IsArchived = 0
            """, P("@MonthStartUtc", SqlDbType.DateTime2, monthStart.ToUniversalTime()));
        return new StatResult(Int(r["Cur"]), Int(r["Prev"]));
    });

    /// <summary>
    /// Non-archived concerns (all types when <paramref name="type"/> is null): total now vs total at the start of the month,
    /// plus how many are still Open (<see cref="StatResult.Extra"/>).
    /// </summary>
    public StatResult GetConcernCount(string? type, DateTime monthStart) => Run(type is null ? "feedback" : type.ToLowerInvariant() + "s", () =>
    {
        DataRow r = FirstRow("""
            SELECT COUNT(*) AS Cur,
                   ISNULL(SUM(CASE WHEN f.DateSubmitted < @MonthStart THEN 1 ELSE 0 END), 0) AS Prev,
                   ISNULL(SUM(CASE WHEN f.Status = 'Open' THEN 1 ELSE 0 END), 0) AS OpenCount
            FROM Feedback f
            WHERE f.IsArchived = 0 AND (@Type IS NULL OR f.Type = @Type) AND (@BranchId IS NULL OR f.BranchId = @BranchId)
            """, P("@MonthStart", SqlDbType.DateTime2, monthStart), P("@Type", SqlDbType.NVarChar, type, 12), BranchParam());
        return new StatResult(Int(r["Cur"]), Int(r["Prev"]), Int(r["OpenCount"]));
    });

    /// <summary>Feedback-type ratings: 4-5 Positive, 3 Neutral, 1-2 Negative (non-archived).</summary>
    public SentimentBreakdown GetFeedbackSentiment() => Run("the feedback chart", () =>
    {
        DataRow r = FirstRow("""
            SELECT ISNULL(SUM(CASE WHEN f.Rating >= 4 THEN 1 ELSE 0 END), 0) AS Positive,
                   ISNULL(SUM(CASE WHEN f.Rating = 3 THEN 1 ELSE 0 END), 0) AS Neutral,
                   ISNULL(SUM(CASE WHEN f.Rating <= 2 THEN 1 ELSE 0 END), 0) AS Negative
            FROM Feedback f
            WHERE f.Type = 'Feedback' AND f.Rating IS NOT NULL AND f.IsArchived = 0
              AND (@BranchId IS NULL OR f.BranchId = @BranchId)
            """, BranchParam());
        return new SentimentBreakdown(Int(r["Positive"]), Int(r["Neutral"]), Int(r["Negative"]));
    });

    /// <summary>Latest non-archived concerns of one type (e.g. Complaint).</summary>
    public IReadOnlyList<ConcernEntry> GetRecentConcerns(string type, int top) => Run("recent " + type.ToLowerInvariant() + "s", () =>
        ReadConcerns(Query("""
            SELECT TOP (@Top) f.FeedbackId, f.Type, f.Subject, f.Status, b.BranchName, f.DateSubmitted
            FROM Feedback f INNER JOIN Branches b ON b.BranchId = f.BranchId
            WHERE f.IsArchived = 0 AND f.Type = @Type AND (@BranchId IS NULL OR f.BranchId = @BranchId)
            ORDER BY f.DateSubmitted DESC, f.FeedbackId DESC
            """, P("@Top", SqlDbType.Int, top), P("@Type", SqlDbType.NVarChar, type, 12), BranchParam())));

    /// <summary>Bell (Admin): Open complaints and inquiries, newest first.</summary>
    public CountedList<ConcernEntry> GetOpenComplaintsAndInquiries(int top) => Run("open concerns", () =>
    {
        DataTable t = Query("""
            SELECT TOP (@Top) f.FeedbackId, f.Type, f.Subject, f.Status, b.BranchName, f.DateSubmitted, COUNT(*) OVER () AS TotalCount
            FROM Feedback f INNER JOIN Branches b ON b.BranchId = f.BranchId
            WHERE f.IsArchived = 0 AND f.Status = 'Open' AND f.Type IN ('Complaint', 'Inquiry')
              AND (@BranchId IS NULL OR f.BranchId = @BranchId)
            ORDER BY f.DateSubmitted DESC, f.FeedbackId DESC
            """, P("@Top", SqlDbType.Int, top), BranchParam());
        return new CountedList<ConcernEntry>(t.Rows.Count == 0 ? 0 : Int(t.Rows[0]["TotalCount"]), ReadConcerns(t));
    });

    private static List<ConcernEntry> ReadConcerns(DataTable t) => t.Rows.Cast<DataRow>().Select(r => new ConcernEntry(
        Int(r["FeedbackId"]), Str(r["Type"]) ?? "", Str(r["Subject"]) ?? "", Str(r["Status"]) ?? "", Str(r["BranchName"]) ?? "",
        (DateTime)r["DateSubmitted"])).ToList();

    // ================================================================================================
    // Manager (own branch)
    // ================================================================================================

    /// <summary>
    /// Items at or below their reorder level now, and a week ago. The week-ago quantity is rebuilt from StockMovements
    /// (quantity now minus Stock In plus Stock Out since then); items added during the week are left out of "a week ago".
    /// </summary>
    public StatResult GetLowStockCount(DateTime since) => Run("inventory", () =>
    {
        // Per-item flags first (SQL Server can't aggregate over a subquery), then the two totals.
        DataRow r = FirstRow("""
            SELECT ISNULL(SUM(x.LowNow), 0) AS Cur, ISNULL(SUM(x.LowBefore), 0) AS Prev
            FROM (
                SELECT CASE WHEN i.Quantity <= i.ReorderLevel THEN 1 ELSE 0 END AS LowNow,
                       CASE WHEN i.Quantity - ISNULL(m.NetChange, 0) <= i.ReorderLevel
                             AND NOT EXISTS (SELECT 1 FROM StockMovements s WHERE s.InventoryId = i.InventoryId
                                             AND s.Reason = 'Starting stock' AND s.MovementDate >= @Since)
                            THEN 1 ELSE 0 END AS LowBefore
                FROM Inventory i
                OUTER APPLY (SELECT SUM(CASE WHEN sm.MovementType = 'In' THEN sm.Quantity ELSE -sm.Quantity END) AS NetChange
                             FROM StockMovements sm WHERE sm.InventoryId = i.InventoryId AND sm.MovementDate >= @Since) m
                WHERE i.IsArchived = 0 AND (@BranchId IS NULL OR i.BranchId = @BranchId)
            ) x
            """, P("@Since", SqlDbType.Date, since.Date), BranchParam());
        return new StatResult(Int(r["Cur"]), Int(r["Prev"]));
    });

    /// <summary>Bell (Manager): items at or below reorder level, lowest first.</summary>
    public CountedList<LowStockEntry> GetLowStockItems(int top) => Run("low-stock items", () =>
    {
        DataTable t = Query("""
            SELECT TOP (@Top) i.InventoryId, i.ItemName, i.Quantity, i.ReorderLevel, i.Unit, COUNT(*) OVER () AS TotalCount
            FROM Inventory i
            WHERE i.IsArchived = 0 AND i.Quantity <= i.ReorderLevel AND (@BranchId IS NULL OR i.BranchId = @BranchId)
            ORDER BY i.Quantity - i.ReorderLevel, i.ItemName
            """, P("@Top", SqlDbType.Int, top), BranchParam());
        var items = t.Rows.Cast<DataRow>().Select(r => new LowStockEntry(Int(r["InventoryId"]), Str(r["ItemName"]) ?? "",
            Int(r["Quantity"]), Int(r["ReorderLevel"]), Str(r["Unit"]))).ToList();
        return new CountedList<LowStockEntry>(t.Rows.Count == 0 ? 0 : Int(t.Rows[0]["TotalCount"]), items);
    });

    /// <summary>Active promos (Active, within dates, for this branch or all branches) today vs on <paramref name="previousDay"/>.</summary>
    public StatResult GetActivePromoCount(DateTime today, DateTime previousDay) => Run("promotions", () =>
    {
        DataRow r = FirstRow("""
            SELECT ISNULL(SUM(CASE WHEN @Today BETWEEN p.StartDate AND p.EndDate THEN 1 ELSE 0 END), 0) AS Cur,
                   ISNULL(SUM(CASE WHEN @PrevDay BETWEEN p.StartDate AND p.EndDate THEN 1 ELSE 0 END), 0) AS Prev
            FROM Promotions p
            WHERE p.IsActive = 1 AND (@BranchId IS NULL OR p.BranchId IS NULL OR p.BranchId = @BranchId)
            """, P("@Today", SqlDbType.Date, today.Date), P("@PrevDay", SqlDbType.Date, previousDay.Date), BranchParam());
        return new StatResult(Int(r["Cur"]), Int(r["Prev"]));
    });

    /// <summary>Best-selling menu items (by quantity) in a range.</summary>
    public IReadOnlyList<TopMenuEntry> GetTopMenuItems(DateRange range, int top) => Run("top menu items", () =>
    {
        DataTable t = Query($"""
            SELECT TOP (@Top) m.MenuItemId, m.ItemName, m.ImagePath, SUM(oi.Quantity) AS QuantitySold, SUM(oi.LineTotal) AS Revenue
            FROM OrderItems oi
            INNER JOIN Orders o ON o.OrderId = oi.OrderId
            INNER JOIN MenuItems m ON m.MenuItemId = oi.MenuItemId
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
              AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            GROUP BY m.MenuItemId, m.ItemName, m.ImagePath
            ORDER BY QuantitySold DESC, Revenue DESC
            """, P("@Top", SqlDbType.Int, top), P("@From", SqlDbType.DateTime2, range.From),
            P("@To", SqlDbType.DateTime2, range.To), BranchParam());
        return t.Rows.Cast<DataRow>().Select(r => new TopMenuEntry(Int(r["MenuItemId"]), Str(r["ItemName"]) ?? "",
            Str(r["ImagePath"]), Int(r["QuantitySold"]), Dec(r["Revenue"]))).ToList();
    });

    // ================================================================================================
    // Staff (own branch, today)
    // ================================================================================================

    /// <summary>Customers registered in each range (shop-wide: the Customers table has no branch).</summary>
    public StatResult GetCustomersRegistered(DateRange current, DateRange previous) => Run("customers", () =>
    {
        DataRow r = FirstRow("""
            SELECT ISNULL(SUM(CASE WHEN c.CreatedAt >= @CurFrom AND c.CreatedAt < @CurTo THEN 1 ELSE 0 END), 0) AS Cur,
                   ISNULL(SUM(CASE WHEN c.CreatedAt >= @PrevFrom AND c.CreatedAt < @PrevTo THEN 1 ELSE 0 END), 0) AS Prev
            FROM Customers c
            WHERE c.IsArchived = 0
              AND ((c.CreatedAt >= @CurFrom AND c.CreatedAt < @CurTo) OR (c.CreatedAt >= @PrevFrom AND c.CreatedAt < @PrevTo))
            """, RangeParams(current, previous, utc: true));
        return new StatResult(Int(r["Cur"]), Int(r["Prev"]));
    });

    /// <summary>Latest paid orders in a range for the branch in scope.</summary>
    public IReadOnlyList<RecentOrderEntry> GetRecentOrders(DateRange range, int top) => Run("recent orders", () =>
    {
        DataTable t = Query($"""
            SELECT TOP (@Top) o.OrderId, o.OrderDate, o.OrderType, o.Total, ISNULL(c.FullName, 'Walk-In') AS CustomerName
            FROM Orders o LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
              AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            ORDER BY o.OrderDate DESC, o.OrderId DESC
            """, P("@Top", SqlDbType.Int, top), P("@From", SqlDbType.DateTime2, range.From),
            P("@To", SqlDbType.DateTime2, range.To), BranchParam());
        return t.Rows.Cast<DataRow>().Select(r => new RecentOrderEntry(Int(r["OrderId"]), (DateTime)r["OrderDate"],
            Str(r["OrderType"]) ?? "", Dec(r["Total"]), Str(r["CustomerName"]) ?? "Walk-In")).ToList();
    });

    /// <summary>Paid orders the signed-in user processed in a range.</summary>
    public int GetOrdersProcessedBy(int userId, DateRange range) => Run("your orders", () =>
        Int(Scalar($"""
            SELECT COUNT(*) FROM Orders o
            WHERE o.StaffUserId = @UserId AND o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
            """, P("@UserId", SqlDbType.Int, userId), P("@From", SqlDbType.DateTime2, range.From),
            P("@To", SqlDbType.DateTime2, range.To))));
}
