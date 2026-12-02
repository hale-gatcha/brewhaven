namespace BrewHaven.WinForms.Forms.Dashboard;

/// <summary>
/// Staff dashboard (own branch, today vs yesterday): Today's Orders, Total Sales, Customers Registered Today; Recent Orders
/// of today with an Order Type badge; and a "Keep up the great work!" card. No Pending Orders card: payment happens right
/// after Place Order. Clicks: Today's Orders = read-only order list (double-click for items and payment); Total Sales =
/// today's payments by method; Customers Registered Today = Customer Registration filtered to today.
/// </summary>
public partial class StaffDashboardView : DashboardViewBase
{
    private DateRange today;

    public StaffDashboardView()
    {
        InitializeComponent();
        UseBanner(banner);
        cheerCard.FirstName = FirstName;
        today = TrendCalculator.Today(DateTime.Now).Current;

        cardOrders.Clicked += (_, _) => DrillDownDialog.ShowOrders(DialogOwner, "Today's Orders",
            $"Paid orders today ({today.From:dddd, MMM d}), your branch", () => Service.GetOrders(today.From, today.To));
        cardSales.Clicked += (_, _) => DrillDownDialog.ShowList(DialogOwner, "Total Sales (today)",
            $"Today's payments grouped by method (Cash / Card / E-Wallet), your branch", () => Service.GetPaymentsByMethod(today.From, today.To));
        cardCustomers.Clicked += (_, _) => Open(PageKeys.CustomerRegistration, new PageFilter(PageFilter.RegisteredToday, "Registered today"));
    }

    protected override IEnumerable<Task> LoadWidgets()
    {
        var (current, yesterday) = TrendCalculator.Today(DateTime.Now);
        today = current;
        int userId = Session.CurrentUser?.UserId ?? 0;

        yield return LoadWidgetAsync(cardOrders, () => Service.GetOrderCount(current, yesterday),
            r => cardOrders.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardSales, () => Service.GetSalesTotal(current, yesterday),
            r => cardSales.SetValue(Fmt.Peso(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(cardCustomers, () => Service.GetCustomersRegistered(current, yesterday),
            r => cardCustomers.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        yield return LoadWidgetAsync(pnlOrders, () => Service.GetRecentOrders(current, 5),
            list => pnlOrders.SetItems(list.Select(o => new OrderListItem(o)).ToList<Control>(), "No orders yet today."));

        yield return LoadWidgetAsync(cheerCard, () => Service.GetOrdersProcessedBy(userId, current),
            count => cheerCard.OrdersToday = count);
    }
}
