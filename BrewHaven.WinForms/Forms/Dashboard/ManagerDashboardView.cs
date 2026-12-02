namespace BrewHaven.WinForms.Forms.Dashboard;

/// <summary>
/// Manager dashboard (own branch, this week vs last week): Total Sales, Total Orders, Inventory Low, Active Promos and
/// At-Risk Customers (no paid order for 30+ days, the same rule as Retention Actions); Sales Trend line chart; Top Menu.
/// Clicks: Total Sales = View Sales (weekly); Total Orders = read-only order list; Inventory Low = Inventory (low stock);
/// Active Promos = Manage Promotions (active); At-Risk = Retention Actions; a chart point = that day's orders.
/// </summary>
public partial class ManagerDashboardView : DashboardViewBase
{
    private static readonly string[] Days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
    private readonly RetentionService retentionService = new();
    private DateRange week, lastWeek;

    public ManagerDashboardView()
    {
        InitializeComponent();
        pnlTrend.SetContent(chartTrend);
        UseBanner(banner);
        (week, lastWeek) = TrendCalculator.WeekToDate(DateTime.Now);

        cardSales.Clicked += (_, _) => Open(PageKeys.ViewSales, new PageFilter(PageFilter.WeeklySales, "Weekly sales"), ShowWeekOrders);
        cardOrders.Clicked += (_, _) => ShowWeekOrders();
        cardLowStock.Clicked += (_, _) => Open(PageKeys.Inventory, new PageFilter(PageFilter.LowStock, "Low stock"));
        cardPromos.Clicked += (_, _) => Open(PageKeys.Promotions, new PageFilter(PageFilter.ActivePromos, "Active promos"));
        cardAtRisk.Clicked += (_, _) => Open(PageKeys.RetentionActions,
            new PageFilter(PageFilter.AtRisk, $"Inactive {RetentionRules.DefaultInactiveDays}+ days", RetentionRules.DefaultInactiveDays.ToString()));
        chartTrend.ElementClicked += (_, day) => DrillDownDialog.ShowOrders(DialogOwner, $"{Days[day]} sales",
            $"Paid orders on {Days[day]} this week ({week.From.AddDays(day):MMM d}) and last week ({lastWeek.From.AddDays(day):MMM d}), your branch",
            () => Service.GetOrders(lastWeek.From, week.From.AddDays(7), dayIndex: day));
        pnlTopMenu.ViewAllClicked += (_, _) => Open(PageKeys.ViewSales, new PageFilter(PageFilter.WeeklySales, "Weekly sales"));
    }

    private void ShowWeekOrders() => DrillDownDialog.ShowOrders(DialogOwner, "Total Orders",
        $"Paid orders this week ({week.From:MMM d} to {week.To.AddDays(-1):MMM d}), your branch", () => Service.GetOrders(week.From, week.To));

    protected override IEnumerable<Task> LoadWidgets()
    {
        DateTime now = DateTime.Now;
        (week, lastWeek) = TrendCalculator.WeekToDate(now);
        DateRange thisWeek = week, previousWeek = lastWeek;
        var fullWeek = new DateRange(thisWeek.From, thisWeek.From.AddDays(7));
        var fullLastWeek = new DateRange(thisWeek.From.AddDays(-7), thisWeek.From);

        yield return LoadWidgetAsync(cardSales, () => Service.GetSalesTotal(thisWeek, previousWeek),
            r => cardSales.SetValue(Fmt.Peso(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardOrders, () => Service.GetOrderCount(thisWeek, previousWeek),
            r => cardOrders.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardLowStock, () => Service.GetLowStockCount(now.Date.AddDays(-7)),
            r => cardLowStock.SetValue($"{r.Current:N0} {(r.Current == 1 ? "Item" : "Items")}", TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardPromos, () => Service.GetActivePromoCount(now.Date, now.Date.AddDays(-7)),
            r => cardPromos.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardAtRisk, () => retentionService.CountAtRisk(RetentionRules.DefaultInactiveDays),
            count => cardAtRisk.SetValue(Fmt.Count(count), null, $"{RetentionRules.DefaultInactiveDays}+ days"));

        // The chart shows the whole week: days after today stay empty for This Week.
        yield return LoadWidgetAsync(pnlTrend, () => Service.GetSalesByWeekday(fullWeek, fullLastWeek, hideFutureDays: true),
            s => chartTrend.SetData(WeekDays,
            [
                new ChartSeries("This Week", Ui.DarkChocolate, s.Current),
                new ChartSeries("Last Week", Ui.WarmSand, s.Previous),
            ]));

        yield return LoadWidgetAsync(pnlTopMenu, () => Service.GetTopMenuItems(thisWeek, 5),
            list => pnlTopMenu.SetItems(list.Select((item, i) => new TopMenuListItem(item, i + 1)).ToList<Control>(), "No sales yet this week."));
    }
}
