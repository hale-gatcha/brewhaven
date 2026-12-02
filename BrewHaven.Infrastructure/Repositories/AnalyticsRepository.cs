using Microsoft.Data.SqlClient;
using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>
/// The six graphs on Reports &gt; Analytics. Admin: all branches or the chosen branch; Manager: always their own branch
/// (the requested branch is ignored). Other roles are refused. Paid orders = Status Completed / Paid.
/// </summary>
public sealed class AnalyticsRepository
{
    private const string PaidStatuses = "('Completed', 'Paid')";

    private static int? Scope(AnalyticsFilter f)
    {
        UserAccount user = RoleGuard.Require(RoleGuard.Admin, RoleGuard.Manager);
        return RoleGuard.ScopeBranch(user, f.BranchId);
    }

    private static SqlParameter[] Params(AnalyticsFilter f, int? branch, DateTime? from = null, DateTime? to = null) =>
    [
        P("@From", SqlDbType.DateTime2, (from ?? f.From).Date), P("@To", SqlDbType.DateTime2, to ?? f.ToExclusive),
        P("@BranchId", SqlDbType.Int, branch),
    ];

    /// <summary>SQL for the start of the bucket an order falls in (Monday weeks, whatever SET DATEFIRST is). Never user text.</summary>
    public static string BucketSql(TimeGrouping g, string column = "o.OrderDate") => g switch
    {
        TimeGrouping.Day => $"CAST(CAST({column} AS date) AS datetime2)",
        TimeGrouping.Week => $"CAST(DATEADD(DAY, -(DATEDIFF(DAY, '19000101', {column}) % 7), CAST({column} AS date)) AS datetime2)",
        _ => $"CAST(DATEFROMPARTS(YEAR({column}), MONTH({column}), 1) AS datetime2)",
    };

    public static DateTime BucketStart(DateTime d, TimeGrouping g) => g switch
    {
        TimeGrouping.Day => d.Date,
        TimeGrouping.Week => TrendCalculator.StartOfWeek(d),
        _ => TrendCalculator.StartOfMonth(d),
    };

    public static DateTime NextBucket(DateTime start, TimeGrouping g) => g switch
    {
        TimeGrouping.Day => start.AddDays(1),
        TimeGrouping.Week => start.AddDays(7),
        _ => start.AddMonths(1),
    };

    /// <summary>Every bucket from <paramref name="from"/> to <paramref name="toExclusive"/>, clipped to the range.</summary>
    public static List<(DateTime Start, DateTime End)> Buckets(DateTime from, DateTime toExclusive, TimeGrouping g)
    {
        var list = new List<(DateTime, DateTime)>();
        for (DateTime b = BucketStart(from, g); b < toExclusive && list.Count < 400; b = NextBucket(b, g))
            list.Add((b < from ? from.Date : b, NextBucket(b, g) > toExclusive ? toExclusive : NextBucket(b, g)));
        return list;
    }

    /// <summary>1. Sales Trend: paid sales per bucket in [from, toExclusive), with empty buckets filled in.</summary>
    public List<TimeBucket> GetSalesTrend(AnalyticsFilter f, DateTime from, DateTime toExclusive)
    {
        int? branch = Scope(f);
        DataTable t = Query($"""
            SELECT {BucketSql(f.Grouping)} AS Bucket, SUM(o.Total) AS Sales, COUNT(*) AS Orders
            FROM Orders o
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            GROUP BY {BucketSql(f.Grouping)}
            """, Params(f, branch, from, toExclusive));
        var byStart = t.Rows.Cast<DataRow>().ToDictionary(r => (DateTime)r["Bucket"], r => ((decimal)r["Sales"], (int)r["Orders"]));
        return Buckets(from, toExclusive, f.Grouping).Select(b =>
        {
            byStart.TryGetValue(BucketStart(b.Start, f.Grouping), out var v);
            return new TimeBucket(b.Start, b.End, v.Item1, v.Item2);
        }).ToList();
    }

    /// <summary>2. Top-Selling Menu Items: top 10 by quantity sold.</summary>
    public List<NamedValue> GetTopItems(AnalyticsFilter f, int top = 10)
    {
        int? branch = Scope(f);
        DataTable t = Query($"""
            SELECT TOP (@Top) m.MenuItemId, m.ItemName, SUM(oi.Quantity) AS Qty, SUM(oi.LineTotal) AS Revenue
            FROM OrderItems oi
            INNER JOIN Orders o ON o.OrderId = oi.OrderId
            INNER JOIN MenuItems m ON m.MenuItemId = oi.MenuItemId
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            GROUP BY m.MenuItemId, m.ItemName
            ORDER BY Qty DESC, Revenue DESC
            """, [.. Params(f, branch), P("@Top", SqlDbType.Int, top)]);
        return t.Rows.Cast<DataRow>().Select(r => new NamedValue((int)r["MenuItemId"], (string)r["ItemName"], (decimal)r["Revenue"], (int)r["Qty"])).ToList();
    }

    /// <summary>Total quantity of all items sold in the range (for the "share of items sold" insight).</summary>
    public int GetTotalItemsSold(AnalyticsFilter f)
    {
        int? branch = Scope(f);
        return Convert.ToInt32(Scalar($"""
            SELECT ISNULL(SUM(oi.Quantity), 0) FROM OrderItems oi INNER JOIN Orders o ON o.OrderId = oi.OrderId
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            """, Params(f, branch)));
    }

    /// <summary>3a (Admin). Sales by Branch: every active branch, highest first (branches with no sales show 0).</summary>
    public List<NamedValue> GetSalesByBranch(AnalyticsFilter f)
    {
        int? branch = Scope(f);
        DataTable t = Query($"""
            SELECT b.BranchId, b.BranchName, ISNULL(SUM(o.Total), 0) AS Sales, COUNT(o.OrderId) AS Orders
            FROM Branches b
            LEFT JOIN Orders o ON o.BranchId = b.BranchId AND o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
            WHERE ((b.IsActive = 1 AND b.IsArchived = 0) OR o.OrderId IS NOT NULL) AND (@BranchId IS NULL OR b.BranchId = @BranchId)
            GROUP BY b.BranchId, b.BranchName
            ORDER BY Sales DESC, b.BranchName
            """, Params(f, branch));
        return t.Rows.Cast<DataRow>().Select(r => new NamedValue((int)r["BranchId"], (string)r["BranchName"], (decimal)r["Sales"], (int)r["Orders"])).ToList();
    }

    /// <summary>3b (Manager). Sales by Hour of Day: orders and sales per hour (0-23, only hours that have orders).</summary>
    public List<HourValue> GetSalesByHour(AnalyticsFilter f)
    {
        int? branch = Scope(f);
        DataTable t = Query($"""
            SELECT DATEPART(HOUR, o.OrderDate) AS Hr, COUNT(*) AS Orders, SUM(o.Total) AS Sales
            FROM Orders o
            WHERE o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            GROUP BY DATEPART(HOUR, o.OrderDate)
            ORDER BY Hr
            """, Params(f, branch));
        return t.Rows.Cast<DataRow>().Select(r => new HourValue((int)r["Hr"], (int)r["Orders"], (decimal)r["Sales"])).ToList();
    }

    /// <summary>4. Feedback Sentiment from Feedback-type ratings submitted in the range (4-5 / 3 / 1-2).</summary>
    public SentimentBreakdown GetSentiment(AnalyticsFilter f)
    {
        int? branch = Scope(f);
        DataRow r = Query("""
            SELECT ISNULL(SUM(CASE WHEN f.Rating >= 4 THEN 1 ELSE 0 END), 0) AS Positive,
                   ISNULL(SUM(CASE WHEN f.Rating = 3 THEN 1 ELSE 0 END), 0) AS Neutral,
                   ISNULL(SUM(CASE WHEN f.Rating <= 2 THEN 1 ELSE 0 END), 0) AS Negative
            FROM Feedback f
            WHERE f.Type = 'Feedback' AND f.Rating IS NOT NULL AND f.IsArchived = 0
              AND f.DateSubmitted >= @From AND f.DateSubmitted < @To AND (@BranchId IS NULL OR f.BranchId = @BranchId)
            """, Params(f, branch)).Rows[0];
        return new SentimentBreakdown(Convert.ToInt32(r["Positive"]), Convert.ToInt32(r["Neutral"]), Convert.ToInt32(r["Negative"]));
    }

    /// <summary>5. Complaints per Category (Type = Complaint), highest first.</summary>
    public List<NamedValue> GetComplaintsByCategory(AnalyticsFilter f)
    {
        int? branch = Scope(f);
        DataTable t = Query("""
            SELECT f.Category, COUNT(*) AS Complaints
            FROM Feedback f
            WHERE f.Type = 'Complaint' AND f.IsArchived = 0
              AND f.DateSubmitted >= @From AND f.DateSubmitted < @To AND (@BranchId IS NULL OR f.BranchId = @BranchId)
            GROUP BY f.Category
            ORDER BY Complaints DESC, f.Category
            """, Params(f, branch));
        return t.Rows.Cast<DataRow>().Select((r, i) => new NamedValue(i, (string)r["Category"], (int)r["Complaints"], (int)r["Complaints"])).ToList();
    }

    /// <summary>
    /// 6. Customer Retention per week or month: customers with a paid order in the bucket, split into New (first paid order
    /// ever falls in this bucket) and Returning (had a paid order before the bucket and ordered again in it). Walk-ins aren't counted.
    /// </summary>
    public List<RetentionBucket> GetRetention(AnalyticsFilter f, TimeGrouping grouping)
    {
        int? branch = Scope(f);
        string bucket = BucketSql(grouping);
        DataTable t = Query($"""
            WITH Visits AS (
                SELECT DISTINCT o.CustomerId, {bucket} AS Bucket
                FROM Orders o
                WHERE o.CustomerId IS NOT NULL AND o.Status IN {PaidStatuses} AND o.OrderDate >= @From AND o.OrderDate < @To
                  AND (@BranchId IS NULL OR o.BranchId = @BranchId)
            ), Firsts AS (
                SELECT o.CustomerId, MIN(o.OrderDate) AS FirstOrder
                FROM Orders o WHERE o.CustomerId IS NOT NULL AND o.Status IN {PaidStatuses}
                GROUP BY o.CustomerId
            )
            SELECT v.Bucket,
                   SUM(CASE WHEN fi.FirstOrder >= v.Bucket THEN 1 ELSE 0 END) AS NewCustomers,
                   SUM(CASE WHEN fi.FirstOrder < v.Bucket THEN 1 ELSE 0 END) AS Returning
            FROM Visits v INNER JOIN Firsts fi ON fi.CustomerId = v.CustomerId
            GROUP BY v.Bucket
            """, Params(f, branch));
        var byStart = t.Rows.Cast<DataRow>().ToDictionary(r => (DateTime)r["Bucket"], r => ((int)r["NewCustomers"], (int)r["Returning"]));
        return Buckets(f.From, f.ToExclusive, grouping).Select(b =>
        {
            byStart.TryGetValue(BucketStart(b.Start, grouping), out var v);
            return new RetentionBucket(b.Start, b.End, v.Item1, v.Item2);
        }).ToList();
    }

    /// <summary>Branches for the Admin filter (Manager: only their own).</summary>
    public DataTable GetBranches()
    {
        UserAccount user = RoleGuard.Require(RoleGuard.Admin, RoleGuard.Manager);
        return Query("SELECT BranchId, BranchName FROM Branches WHERE IsArchived = 0 AND (@BranchId IS NULL OR BranchId = @BranchId) ORDER BY BranchName",
            P("@BranchId", SqlDbType.Int, RoleGuard.ScopeBranch(user, null)));
    }
}
