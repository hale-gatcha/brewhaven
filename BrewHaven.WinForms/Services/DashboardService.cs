using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Role dashboards (KPI cards, charts, drill-downs), on top of <see cref="DashboardRepository"/>,
/// <see cref="DrillDownRepository"/> and <see cref="CustomerActionsRepository"/>.</summary>
public sealed class DashboardService
{
    private readonly DashboardRepository dashboard = new();
    private readonly DrillDownRepository drillDown = new();
    private readonly CustomerActionsRepository retention = new();

    // KPI cards
    public StatResult GetSalesTotal(DateRange current, DateRange previous) => dashboard.GetSalesTotal(current, previous);
    public StatResult GetOrderCount(DateRange current, DateRange previous) => dashboard.GetOrderCount(current, previous);
    public StatResult GetTotalUsers(DateTime monthStart) => dashboard.GetTotalUsers(monthStart);
    public StatResult GetBranchCount(DateTime monthStart) => dashboard.GetBranchCount(monthStart);
    public StatResult GetTotalCustomers(DateTime monthStart) => dashboard.GetTotalCustomers(monthStart);
    public StatResult GetConcernCount(string? type, DateTime monthStart) => dashboard.GetConcernCount(type, monthStart);
    public StatResult GetLowStockCount(DateTime since) => dashboard.GetLowStockCount(since);
    public StatResult GetActivePromoCount(DateTime today, DateTime previousDay) => dashboard.GetActivePromoCount(today, previousDay);
    public StatResult GetCustomersRegistered(DateRange current, DateRange previous) => dashboard.GetCustomersRegistered(current, previous);
    public int GetOrdersProcessedBy(int userId, DateRange range) => dashboard.GetOrdersProcessedBy(userId, range);
    public int CountAtRisk(int days) => retention.CountAtRisk(days);

    // Charts and lists
    public WeeklySeries GetSalesByWeekday(DateRange current, DateRange previous, bool hideFutureDays) =>
        dashboard.GetSalesByWeekday(current, previous, hideFutureDays);
    public SentimentBreakdown GetFeedbackSentiment() => dashboard.GetFeedbackSentiment();
    public IReadOnlyList<ActivityEntry> GetRecentActivities(int top) => dashboard.GetRecentActivities(top);
    public IReadOnlyList<ConcernEntry> GetRecentConcerns(string type, int top) => dashboard.GetRecentConcerns(type, top);
    public IReadOnlyList<TopMenuEntry> GetTopMenuItems(DateRange range, int top) => dashboard.GetTopMenuItems(range, top);
    public IReadOnlyList<RecentOrderEntry> GetRecentOrders(DateRange range, int top) => dashboard.GetRecentOrders(range, top);

    // Drill-downs (the rows behind a clicked card or chart)
    public DataTable GetBranches() => drillDown.GetBranches();
    public DataTable GetSalesByBranchAndDay(DateTime from, DateTime toExclusive) => drillDown.GetSalesByBranchAndDay(from, toExclusive);
    public DataTable GetCustomers() => drillDown.GetCustomers();
    public DataTable GetOrders(DateTime from, DateTime toExclusive, int? dayIndex = null, int? hour = null, int? branchId = null, int? menuItemId = null) =>
        drillDown.GetOrders(from, toExclusive, dayIndex, hour, branchId, menuItemId);
    public DataTable GetPaymentsByMethod(DateTime from, DateTime toExclusive) => drillDown.GetPaymentsByMethod(from, toExclusive);
    public DataTable GetConcerns(string? type = null, string? ratingBand = null, string? category = null,
        DateTime? from = null, DateTime? toExclusive = null, int? branchId = null) =>
        drillDown.GetConcerns(type, ratingBand, category, from, toExclusive, branchId);
}
