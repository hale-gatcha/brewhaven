using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Reports and View Sales, on top of <see cref="ReportRepository"/>.</summary>
public sealed class ReportService
{
    private readonly ReportRepository reports = new();
    private readonly BranchRepository branches = new();

    public static (DateTime From, DateTime To, string Label) SalesRange(string period, DateTime date) => ReportRepository.SalesRange(period, date);

    public DataTable GetBranches() => branches.GetLookup();
    public DataTable GetReport(string type, int branchId, DateTime from, DateTime to) => reports.GetReport(type, branchId, from, to);
    public DataTable GetSalesByPeriod(string period, DateTime from, DateTime to, int branchId) => reports.GetSalesByPeriod(period, from, to, branchId);
    public DataTable GetTopItems(DateTime from, DateTime to, int branchId) => reports.GetTopItems(from, to, branchId);
    public DataTable GetPromoUsage(DateTime from, DateTime to, int branchId) => reports.GetPromoUsage(from, to, branchId);

    public static decimal Sum(DataTable t, string column) =>
        t.Rows.Cast<DataRow>().Where(r => r[column] != DBNull.Value).Sum(r => Convert.ToDecimal(r[column]));

    private static int Count(DataTable t, string column, string value) => t.Rows.Cast<DataRow>().Count(r => r[column] as string == value);

    /// <summary>The summary figures shown above a report (and in its CSV / print).</summary>
    /// <summary>
    /// The DataView row filter for the rows behind one summary line (used when a summary figure is clicked).
    /// Lines that describe the whole report (totals, averages) return "" = every row.
    /// </summary>
    public static string SummaryRowFilter(string type, string line)
    {
        string label = line.Split(':')[0].Trim();
        return (type, label) switch
        {
            ("Sales", "Discounts given") => "Discount > 0",
            ("Orders", "Paid / completed") or ("Orders", "Completed sales") => "Status IN ('Paid', 'Completed')",
            ("Orders", "Pending") => "Status = 'Pending'",
            ("Orders", "Cancelled") => "Status = 'Cancelled'",
            ("Customer Feedback", "Feedback" or "Inquiry" or "Complaint") => $"Type = '{label}'",
            ("Customer Feedback", "Open" or "In Progress" or "Resolved" or "Closed") => $"Status = '{label}'",
            ("Customer Feedback", "Average rating") => "Rating IS NOT NULL",
            ("Branch Summary", "Open complaints") => "[Open Complaints] > 0",
            ("Branch Summary", "Low-stock items") => "[Low Stock Items] > 0",
            _ => "",
        };
    }

    public static List<string> Summarize(string type, DataTable t)
    {
        var lines = new List<string>();
        switch (type)
        {
            case "Sales":
            {
                decimal sales = Sum(t, "Sales"), orders = Sum(t, "Orders");
                lines.Add($"Total sales: PHP {sales:N2}");
                lines.Add($"Orders: {orders:N0}");
                lines.Add($"Average order: PHP {(orders > 0 ? sales / orders : 0):N2}");
                lines.Add($"Discounts given: PHP {Sum(t, "Discount"):N2}");
                break;
            }
            case "Orders":
            {
                var completed = t.Rows.Cast<DataRow>().Where(r => r["Status"] is "Completed" or "Paid");
                lines.Add($"Orders: {t.Rows.Count:N0}");
                lines.Add($"Paid / completed: {Count(t, "Status", "Paid") + Count(t, "Status", "Completed")}");
                lines.Add($"Pending: {Count(t, "Status", "Pending")}");
                lines.Add($"Cancelled: {Count(t, "Status", "Cancelled")}");
                lines.Add($"Completed sales: PHP {completed.Sum(r => Convert.ToDecimal(r["Total"])):N2}");
                break;
            }
            case "Customer Feedback":
            {
                lines.Add($"Total entries: {t.Rows.Count}");
                foreach (string kind in new[] { "Feedback", "Inquiry", "Complaint" }) lines.Add($"{kind}: {Count(t, "Type", kind)}");
                foreach (string status in new[] { "Open", "In Progress", "Resolved", "Closed" }) lines.Add($"{status}: {Count(t, "Status", status)}");
                var ratings = t.Rows.Cast<DataRow>().Where(r => r["Rating"] != DBNull.Value).Select(r => Convert.ToDouble(r["Rating"])).ToList();
                lines.Add(ratings.Count > 0 ? $"Average rating: {ratings.Average():0.0} / 5" : "Average rating: -");
                break;
            }
            case "Branch Summary":
                lines.Add($"Branches: {t.Rows.Count}");
                lines.Add($"Total sales: PHP {Sum(t, "Sales"):N2}");
                lines.Add($"Completed orders: {Sum(t, "Orders"):N0}");
                lines.Add($"Feedback entries: {Sum(t, "Feedback"):N0}");
                lines.Add($"Open complaints: {Sum(t, "Open Complaints"):N0}");
                lines.Add($"Low-stock items: {Sum(t, "Low Stock Items"):N0}");
                break;
        }
        if (t.Rows.Count == 0) lines.Insert(0, "No records for these filters");
        return lines;
    }
}
