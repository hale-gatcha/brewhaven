namespace BrewHaven.WinForms.Forms.Dashboard;

/// <summary>
/// Super Admin dashboard (all branches): Total Users, Branches, Total Sales this month, Feedback; Sales Overview bar chart
/// (Mon-Sun, this month vs last month); Recent Activities from ActivityLog ("View All" opens the Activity Log page).
/// Every card and bar is clickable: Total Users opens Manage Users (active users); the others open read-only drill-downs.
/// </summary>
public partial class SuperAdminDashboardView : DashboardViewBase
{
    private DateRange month, lastMonth;

    public SuperAdminDashboardView()
    {
        InitializeComponent();
        pnlSales.SetContent(chartSales);
        UseBanner(banner);
        (month, lastMonth) = TrendCalculator.MonthToDate(DateTime.Now);

        cardUsers.Clicked += (_, _) => Open(PageKeys.ManageUsers, new PageFilter(PageFilter.ActiveUsers, "Active users"));
        cardBranches.Clicked += (_, _) => DrillDownDialog.ShowList(DialogOwner, "Branches", "Every branch with its manager, active users and status (read-only)",
            Service.GetBranches);
        cardSales.Clicked += (_, _) => DrillDownDialog.ShowList(DialogOwner, "Total Sales",
            $"Paid sales by day and branch, {month.From:MMM d} to {month.To.AddDays(-1):MMM d, yyyy} (all branches)",
            () => Service.GetSalesByBranchAndDay(month.From, month.To));
        cardFeedback.Clicked += (_, _) => DrillDownDialog.ShowList(DialogOwner, "Feedback",
            "Every customer concern (feedback, inquiries and complaints) that isn't archived, all branches", () => Service.GetConcerns());
        chartSales.ElementClicked += (_, day) => DrillDownDialog.ShowOrders(DialogOwner, $"Sales on {Days[day]}s",
            $"Paid orders on {Days[day]}s this month ({month.From:MMM d} to {month.To.AddDays(-1):MMM d}), all branches",
            () => Service.GetOrders(month.From, month.To, dayIndex: day));
        pnlActivities.ViewAllClicked += (_, _) => Open(PageKeys.ActivityLog);
    }

    private static readonly string[] Days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    protected override IEnumerable<Task> LoadWidgets()
    {
        (month, lastMonth) = TrendCalculator.MonthToDate(DateTime.Now);
        DateRange current = month, previous = lastMonth;
        DateTime monthStart = current.From;

        yield return LoadWidgetAsync(cardUsers, () => Service.GetTotalUsers(monthStart),
            r => cardUsers.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardBranches, () => Service.GetBranchCount(monthStart),
            r => cardBranches.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardSales, () => Service.GetSalesTotal(current, previous),
            r => cardSales.SetValue(Fmt.Peso(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardFeedback, () => Service.GetConcernCount(null, monthStart),
            r => cardFeedback.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous), $"{r.Extra ?? 0} open"));

        yield return LoadWidgetAsync(pnlSales, () => Service.GetSalesByWeekday(current, previous, hideFutureDays: false),
            s => chartSales.SetData(WeekDays,
            [
                new ChartSeries("This Month", Ui.DarkChocolate, s.Current),
                new ChartSeries("Last Month", Ui.SandBeige, s.Previous),
            ]));

        yield return LoadWidgetAsync(pnlActivities, () => Service.GetRecentActivities(5),
            list => pnlActivities.SetItems(list.Select(ActivityListItem.FromActivity).ToList<Control>(), "No activities recorded yet."));
    }
}
