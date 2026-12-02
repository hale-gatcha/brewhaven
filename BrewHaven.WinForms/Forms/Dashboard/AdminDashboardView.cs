namespace BrewHaven.WinForms.Forms.Dashboard;

/// <summary>
/// Admin dashboard (all branches): Total Customers, Complaints, Inquiries, Feedback (with Open counts); Customer Feedback
/// donut (Feedback-type ratings 4-5 Positive, 3 Neutral, 1-2 Negative); Recent Complaints.
/// Clicks: Total Customers = read-only customer list; Complaints / Inquiries / Feedback = Customer Feedback filtered by Type;
/// a donut slice = the feedback behind it.
/// </summary>
public partial class AdminDashboardView : DashboardViewBase
{
    private static readonly string[] Bands = ["Positive", "Neutral", "Negative"];

    public AdminDashboardView()
    {
        InitializeComponent();
        pnlFeedback.SetContent(chartFeedback);
        UseBanner(banner);

        cardCustomers.Clicked += (_, _) => DrillDownDialog.ShowList(DialogOwner, "Total Customers", "Every active customer (read-only)", Service.GetCustomers);
        cardComplaints.Clicked += (_, _) => OpenConcerns("Complaint", "Complaints");
        cardInquiries.Clicked += (_, _) => OpenConcerns("Inquiry", "Inquiries");
        cardFeedback.Clicked += (_, _) => OpenConcerns("Feedback", "Feedback");
        chartFeedback.ElementClicked += (_, slice) => DrillDownDialog.ShowList(DialogOwner, $"{Bands[slice]} feedback",
            slice switch { 0 => "Feedback rated 4 or 5 stars", 1 => "Feedback rated 3 stars", _ => "Feedback rated 1 or 2 stars" } + " (all branches, not archived)",
            () => Service.GetConcerns(ratingBand: Bands[slice]));
        pnlComplaints.ViewAllClicked += (_, _) => OpenConcerns("Complaint", "Complaints");
    }

    /// <summary>Customer Feedback filtered to one Type (or a read-only list if the page isn't available).</summary>
    private void OpenConcerns(string type, string label) =>
        Open(PageKeys.AdminFeedback, new PageFilter(PageFilter.ConcernType, label, type),
            () => DrillDownDialog.ShowList(DialogOwner, label, $"Every {type.ToLowerInvariant()} that isn't archived", () => Service.GetConcerns(type)));

    protected override IEnumerable<Task> LoadWidgets()
    {
        DateTime monthStart = TrendCalculator.StartOfMonth(DateTime.Now);

        yield return LoadWidgetAsync(cardCustomers, () => Service.GetTotalCustomers(monthStart),
            r => cardCustomers.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous)));

        foreach (var (card, type) in new[] { (cardComplaints, "Complaint"), (cardInquiries, "Inquiry"), (cardFeedback, "Feedback") })
        {
            yield return LoadWidgetAsync(card, () => Service.GetConcernCount(type, monthStart),
                r => card.SetValue(Fmt.Count(r.Current), TrendCalculator.Compute(r.Current, r.Previous), $"{r.Extra ?? 0} open"));
        }

        yield return LoadWidgetAsync(pnlFeedback, () => Service.GetFeedbackSentiment(),
            s => chartFeedback.SetData(
            [
                new DonutSlice("Positive", Ui.TrendUp, s.Positive),
                new DonutSlice("Neutral", Ui.TrendFlat, s.Neutral),
                new DonutSlice("Negative", Ui.TrendDown, s.Negative),
            ], $"{s.PositivePercent:0}%", "Positive"));

        yield return LoadWidgetAsync(pnlComplaints, () => Service.GetRecentConcerns("Complaint", 5),
            list => pnlComplaints.SetItems(list.Select(ActivityListItem.FromConcern).ToList<Control>(), "No complaints. Nice!"));
    }
}
