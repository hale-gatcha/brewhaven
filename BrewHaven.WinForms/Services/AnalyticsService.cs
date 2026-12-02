using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>The Analytics tab's six graphs and their drill-downs, on top of <see cref="AnalyticsRepository"/> and <see cref="DrillDownRepository"/>.</summary>
public sealed class AnalyticsService
{
    private readonly AnalyticsRepository analytics = new();
    private readonly DrillDownRepository drillDown = new();

    public static DateTime BucketStart(DateTime d, TimeGrouping g) => AnalyticsRepository.BucketStart(d, g);

    public DataTable GetBranches() => analytics.GetBranches();
    public List<TimeBucket> GetSalesTrend(AnalyticsFilter f, DateTime from, DateTime toExclusive) => analytics.GetSalesTrend(f, from, toExclusive);
    public List<NamedValue> GetTopItems(AnalyticsFilter f, int top = 10) => analytics.GetTopItems(f, top);
    public int GetTotalItemsSold(AnalyticsFilter f) => analytics.GetTotalItemsSold(f);
    public List<NamedValue> GetSalesByBranch(AnalyticsFilter f) => analytics.GetSalesByBranch(f);
    public List<HourValue> GetSalesByHour(AnalyticsFilter f) => analytics.GetSalesByHour(f);
    public SentimentBreakdown GetSentiment(AnalyticsFilter f) => analytics.GetSentiment(f);
    public List<NamedValue> GetComplaintsByCategory(AnalyticsFilter f) => analytics.GetComplaintsByCategory(f);
    public List<RetentionBucket> GetRetention(AnalyticsFilter f, TimeGrouping grouping) => analytics.GetRetention(f, grouping);

    // Drill-downs (the rows behind a clicked bar, slice or point)
    public DataTable GetOrders(DateTime from, DateTime toExclusive, int? dayIndex = null, int? hour = null, int? branchId = null, int? menuItemId = null) =>
        drillDown.GetOrders(from, toExclusive, dayIndex, hour, branchId, menuItemId);
    public DataTable GetConcerns(string? type = null, string? ratingBand = null, string? category = null,
        DateTime? from = null, DateTime? toExclusive = null, int? branchId = null) =>
        drillDown.GetConcerns(type, ratingBand, category, from, toExclusive, branchId);
    public DataTable GetItemSales(int menuItemId, DateTime from, DateTime toExclusive, int? branchId) =>
        drillDown.GetItemSales(menuItemId, from, toExclusive, branchId);
    public DataTable GetRetentionCustomers(DateTime bucketStart, DateTime from, DateTime toExclusive, int? branchId) =>
        drillDown.GetRetentionCustomers(bucketStart, from, toExclusive, branchId);
}
