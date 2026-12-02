using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;

namespace BrewHaven.WinForms.Forms.Reports;

/// <summary>
/// Reports &gt; Analytics: six business-intelligence graphs for a date range (Admin: any or all branches; Manager: own branch,
/// locked). Each graph loads on its own (a failure affects only that panel), shows an Insight line computed from the data,
/// can be exported as PNG, and drills down to the records behind a clicked bar, point or slice.
/// </summary>
public partial class AnalyticsView : UserControl
{
    private readonly AnalyticsService service = new();
    private readonly Dictionary<SectionPanel, string> insights = [];
    private readonly Dictionary<SectionPanel, List<(string Label, string Series, decimal Value)>> chartData = [];
    private AnalyticsFilter filter = new(DateTime.Today.AddDays(-29), DateTime.Today, null, TimeGrouping.Day);
    private bool isAdmin;
    private bool loaded;

    // Data behind the current charts (used by drill-downs).
    private List<TimeBucket> trendBuckets = [];
    private List<NamedValue> topItems = [], branches = [], categories = [];
    private List<int> hours = [];
    private List<RetentionBucket> retentionBuckets = [];
    private TimeGrouping retentionGrouping = TimeGrouping.Week;
    private static readonly string[] Bands = ["Positive", "Neutral", "Negative"];

    public AnalyticsView()
    {
        InitializeComponent();
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        cboGroup.Items.AddRange(["Daily", "Weekly", "Monthly"]);
        cboGroup.SelectedIndex = 0;
        dtpFrom.Value = DateTime.Today.AddDays(-29);
        dtpTo.Value = DateTime.Today;

        pnlTrend.SetContent(chartTrend);
        pnlTopItems.SetContent(chartTopItems);
        pnlBranchHour.SetContent(chartBranchHour);
        pnlSentiment.SetContent(chartSentiment);
        pnlComplaints.SetContent(chartComplaints);
        pnlRetention.SetContent(chartRetention);
        foreach (SectionPanel panel in Panels) panel.ViewAllClicked += (_, _) => ExportPng(panel);

        chartTopItems.ValueFormat = v => $"{v:N0} sold";
        chartTopItems.IntegerAxis = chartComplaints.IntegerAxis = chartRetention.IntegerAxis = true;
        chartBranchHour.AxisFormat = Fmt.Compact;
        chartComplaints.ValueFormat = Fmt.Count; chartComplaints.AxisFormat = Fmt.Compact;
        chartRetention.ValueFormat = v => $"{v:N0} customers"; chartRetention.AxisFormat = Fmt.Compact;

        chartTrend.ElementClicked += (_, i) => DrillTrend(i);
        chartTopItems.ElementClicked += (_, i) => DrillItem(i);
        chartBranchHour.ElementClicked += (_, i) => DrillBranchHour(i);
        chartSentiment.ElementClicked += (_, i) => DrillSentiment(i);
        chartComplaints.ElementClicked += (_, i) => DrillCategory(i);
        chartRetention.ElementClicked += (_, i) => DrillRetention(i);
    }

    private IEnumerable<SectionPanel> Panels => [pnlTrend, pnlTopItems, pnlBranchHour, pnlSentiment, pnlComplaints, pnlRetention];

    private IWin32Window Owner => Ui.DialogOwner(this);

    /// <summary>The branch name for captions (the dropdown may still be loading).</summary>
    private string BranchText => cboBranch.Text.Length > 0 ? cboBranch.Text : isAdmin ? "All branches" : "Your branch";

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        FontHelper.ApplyToAll(this);
        isAdmin = Session.CurrentUser?.RoleName == RoleGuard.Admin;
        pnlBranchHour.Title = isAdmin ? "Sales by Branch" : "Sales by Hour of Day (peak hours)";
        LoadBranches();
    }

    /// <summary>Called when the Analytics tab is shown: the first time it loads the graphs.</summary>
    public void EnsureLoaded()
    {
        if (loaded) return;
        loaded = true;
        _ = RefreshAsync();
    }

    private async void LoadBranches()
    {
        try
        {
            DataTable t = await Task.Run(service.GetBranches);
            if (IsDisposed) return;
            if (isAdmin)
            {
                DataRow all = t.NewRow(); all["BranchId"] = 0; all["BranchName"] = "All branches";
                t.Rows.InsertAt(all, 0);
            }
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = t;
            cboBranch.Enabled = isAdmin;   // Manager: own branch, locked
            if (!isAdmin && t.Rows.Count == 0) lblNotice.Text = "Your account isn't assigned to a branch, so there is nothing to analyze.";
        }
        catch (Exception ex) { Debug.WriteLine(ex); cboBranch.Enabled = false; }
    }

    private void BtnApply_Click(object? sender, EventArgs e) => _ = RefreshAsync();

    private void CboGroup_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (loaded) _ = RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'Date To' must be on or after 'Date From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        int branchId = Convert.ToInt32(cboBranch.SelectedValue ?? 0);
        var grouping = cboGroup.SelectedIndex switch { 1 => TimeGrouping.Week, 2 => TimeGrouping.Month, _ => TimeGrouping.Day };
        filter = new AnalyticsFilter(dtpFrom.Value.Date, dtpTo.Value.Date, branchId > 0 ? branchId : null, grouping);
        retentionGrouping = grouping == TimeGrouping.Month ? TimeGrouping.Month : TimeGrouping.Week;
        lblRange.Text = $"{filter.From:MMM d, yyyy} to {filter.To:MMM d, yyyy}  ·  {BranchText}  ·  Hover a bar, point or slice for exact values; click it to see the records behind it.";
        btnApply.Enabled = false;
        try
        {
            AnalyticsFilter f = filter;
            await Task.WhenAll(LoadTrend(f), LoadTopItems(f), LoadBranchHour(f), LoadSentiment(f), LoadComplaints(f), LoadRetention(f));
        }
        finally { if (!IsDisposed) btnApply.Enabled = true; }
    }

    /// <summary>Runs one graph's query off the UI thread; a failure shows "Unable to load" in that panel only.</summary>
    private async Task LoadGraph<T>(SectionPanel panel, Func<T> query, Action<T> apply)
    {
        panel.State = WidgetState.Loading;
        panel.FooterText = "";
        try
        {
            T data = await Task.Run(query);
            if (IsDisposed) return;
            apply(data);
            panel.State = WidgetState.Ready;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Analytics graph failed: {ex}");
            if (IsDisposed) return;
            panel.State = WidgetState.Error;
            SetInsight(panel, ex is UnauthorizedAccessException ? ex.Message : "This graph could not be loaded.");
        }
    }

    private void SetInsight(SectionPanel panel, string text)
    {
        insights[panel] = text;
        panel.FooterText = "Insight: " + text;
    }

    private string BucketLabel(DateTime start, TimeGrouping g) => g switch
    {
        TimeGrouping.Month => start.ToString("MMM yyyy", CultureInfo.InvariantCulture),
        TimeGrouping.Week => start.ToString("MMM d", CultureInfo.InvariantCulture),
        _ => start.ToString("MMM d", CultureInfo.InvariantCulture),
    };

    private static string Pct(decimal part, decimal whole) => whole == 0 ? "0%" : $"{Math.Round(part * 100 / whole, 0):0}%";

    // ---- 1. Sales Trend (current vs previous period) ----------------------------------------------

    private Task LoadTrend(AnalyticsFilter f)
    {
        TimeSpan length = f.ToExclusive - f.From;
        DateTime prevFrom = f.From - length, prevTo = f.From;
        return LoadGraph(pnlTrend, () => (Current: service.GetSalesTrend(f, f.From, f.ToExclusive), Previous: service.GetSalesTrend(f, prevFrom, prevTo)), data =>
        {
            trendBuckets = data.Current;
            string unit = f.Grouping switch { TimeGrouping.Week => "week", TimeGrouping.Month => "month", _ => "day" };
            string[] labels = data.Current.Select(b => BucketLabel(b.Start, f.Grouping)).ToArray();
            var prev = Enumerable.Range(0, labels.Length).Select(i => i < data.Previous.Count ? (decimal?)data.Previous[i].Value : null).ToArray();
            chartTrend.SetData(labels,
            [
                new ChartSeries("This period", Ui.DarkChocolate, data.Current.Select(b => (decimal?)b.Value).ToArray()),
                new ChartSeries("Previous period", Ui.WarmSand, prev),
            ]);
            chartData[pnlTrend] = [.. data.Current.Select((b, i) => (labels[i], "This period", b.Value)),
                                   .. data.Previous.Select((b, i) => (i < labels.Length ? labels[i] : BucketLabel(b.Start, f.Grouping), "Previous period", b.Value))];

            decimal total = data.Current.Sum(b => b.Value), before = data.Previous.Sum(b => b.Value);
            if (total == 0) { SetInsight(pnlTrend, "No paid sales in this period."); return; }
            TimeBucket best = data.Current.MaxBy(b => b.Value)!;
            TrendInfo change = TrendCalculator.Compute(total, before);
            string vs = change.Text == "New" ? "no sales in the previous period" : $"{change.Text} vs the previous period";
            string bestLabel = f.Grouping == TimeGrouping.Day ? best.Start.ToString("dddd, MMM d", CultureInfo.InvariantCulture) : BucketLabel(best.Start, f.Grouping);
            SetInsight(pnlTrend, $"Sales {Fmt.Peso(total)} ({vs}). Peak {unit}: {bestLabel} with {Fmt.Peso(best.Value)}.");
        });
    }

    private void DrillTrend(int i)
    {
        if (i >= trendBuckets.Count) return;
        TimeBucket b = trendBuckets[i];
        AnalyticsFilter f = filter;
        DrillDownDialog.ShowOrders(Owner, $"Sales: {BucketLabel(b.Start, f.Grouping)}",
            $"Paid orders {b.Start:MMM d} to {b.End.AddDays(-1):MMM d, yyyy}  ·  {BranchText}", () => service.GetOrders(b.Start, b.End, branchId: f.BranchId));
    }

    // ---- 2. Top-Selling Menu Items ----------------------------------------------------------------

    private Task LoadTopItems(AnalyticsFilter f) =>
        LoadGraph(pnlTopItems, () => (Items: service.GetTopItems(f, 10), Total: service.GetTotalItemsSold(f)), data =>
        {
            topItems = data.Items;
            chartTopItems.SetData(data.Items.Select(i => new HorizontalBar(i.Name, i.Count, [$"Sales: {Fmt.Peso2(i.Value)}", $"Share of items sold: {Pct(i.Count, data.Total)}"])),
                "Quantity sold", Ui.CoffeeBrown);
            chartData[pnlTopItems] = data.Items.Select(i => (i.Name, "Quantity sold", (decimal)i.Count)).ToList();
            if (data.Items.Count == 0) { SetInsight(pnlTopItems, "No items sold in this period."); return; }
            NamedValue top = data.Items[0];
            SetInsight(pnlTopItems, $"Top item: {top.Name}, {top.Count:N0} sold ({Pct(top.Count, data.Total)} of all {data.Total:N0} items sold, {Fmt.Peso(top.Value)}).");
        });

    private void DrillItem(int i)
    {
        if (i >= topItems.Count) return;
        NamedValue item = topItems[i];
        AnalyticsFilter f = filter;
        DrillDownDialog.ShowOrders(Owner, $"Sales of {item.Name}", $"Order lines with {item.Name}, {f.From:MMM d} to {f.To:MMM d, yyyy}  ·  {BranchText}",
            () => service.GetItemSales(item.Id, f.From, f.ToExclusive, f.BranchId));
    }

    // ---- 3. Sales by Branch (Admin) / by Hour (Manager) -------------------------------------------

    private static string HourLabel(int h) => h == 0 ? "12 AM" : h < 12 ? $"{h} AM" : h == 12 ? "12 PM" : $"{h - 12} PM";

    private Task LoadBranchHour(AnalyticsFilter f)
    {
        if (isAdmin)
        {
            return LoadGraph(pnlBranchHour, () => service.GetSalesByBranch(f), list =>
            {
                branches = list;
                chartBranchHour.ValueFormat = Fmt.Peso2; chartBranchHour.AxisFormat = Fmt.PesoCompact; chartBranchHour.IntegerAxis = false;
                chartBranchHour.SetData(list.Select(b => b.Name), [new ChartSeries("Sales", Ui.CoffeeBrown, list.Select(b => (decimal?)b.Value).ToArray())]);
                chartData[pnlBranchHour] = list.Select(b => (b.Name, "Sales", b.Value)).ToList();
                decimal total = list.Sum(b => b.Value);
                if (total == 0) { SetInsight(pnlBranchHour, "No paid sales in this period."); return; }
                NamedValue top = list[0], low = list[^1];
                SetInsight(pnlBranchHour, $"Top branch: {top.Name} with {Fmt.Peso(top.Value)} ({Pct(top.Value, total)} of sales, {top.Count:N0} orders)" +
                                          (list.Count > 1 ? $"; lowest: {low.Name} ({Fmt.Peso(low.Value)})." : "."));
            });
        }
        return LoadGraph(pnlBranchHour, () => service.GetSalesByHour(f), list =>
        {
            int first = Math.Min(6, list.Count > 0 ? list.Min(h => h.Hour) : 6), last = Math.Max(22, list.Count > 0 ? list.Max(h => h.Hour) : 22);
            hours = Enumerable.Range(first, last - first + 1).ToList();
            var byHour = list.ToDictionary(h => h.Hour);
            chartBranchHour.ValueFormat = v => $"{v:N0} orders"; chartBranchHour.AxisFormat = Fmt.Compact; chartBranchHour.IntegerAxis = true;
            chartBranchHour.SetData(hours.Select(HourLabel),
                [new ChartSeries("Orders", Ui.CoffeeBrown, hours.Select(h => (decimal?)(byHour.TryGetValue(h, out var v) ? v.Orders : 0)).ToArray())]);
            chartData[pnlBranchHour] = hours.Select(h => (HourLabel(h), "Orders", (decimal)(byHour.TryGetValue(h, out var v) ? v.Orders : 0))).ToList();
            if (list.Count == 0) { SetInsight(pnlBranchHour, "No orders in this period."); return; }
            HourValue peak = list.MaxBy(h => h.Orders)!, quiet = list.MinBy(h => h.Orders)!;
            SetInsight(pnlBranchHour, $"Peak hour: {HourLabel(peak.Hour)} with {peak.Orders:N0} orders ({Fmt.Peso(peak.Sales)}); quietest: {HourLabel(quiet.Hour)} ({quiet.Orders:N0}).");
        });
    }

    private void DrillBranchHour(int i)
    {
        AnalyticsFilter f = filter;
        if (isAdmin)
        {
            if (i >= branches.Count) return;
            NamedValue b = branches[i];
            DrillDownDialog.ShowOrders(Owner, $"Sales: {b.Name}", $"Paid orders at {b.Name}, {f.From:MMM d} to {f.To:MMM d, yyyy}",
                () => service.GetOrders(f.From, f.ToExclusive, branchId: b.Id));
            return;
        }
        if (i >= hours.Count) return;
        int hour = hours[i];
        DrillDownDialog.ShowOrders(Owner, $"Orders at {HourLabel(hour)}", $"Paid orders placed {HourLabel(hour)} to {HourLabel((hour + 1) % 24)}, {f.From:MMM d} to {f.To:MMM d, yyyy}, your branch",
            () => service.GetOrders(f.From, f.ToExclusive, hour: hour));
    }

    // ---- 4. Feedback Sentiment --------------------------------------------------------------------

    private Task LoadSentiment(AnalyticsFilter f) =>
        LoadGraph(pnlSentiment, () => service.GetSentiment(f), s =>
        {
            chartSentiment.SetData(
            [
                new DonutSlice("Positive", Ui.TrendUp, s.Positive),
                new DonutSlice("Neutral", Ui.TrendFlat, s.Neutral),
                new DonutSlice("Negative", Ui.TrendDown, s.Negative),
            ], $"{s.PositivePercent:0}%", "Positive");
            chartData[pnlSentiment] = [("Positive (4-5)", "Ratings", s.Positive), ("Neutral (3)", "Ratings", s.Neutral), ("Negative (1-2)", "Ratings", s.Negative)];
            if (s.Total == 0) { SetInsight(pnlSentiment, "No rated feedback in this period."); return; }
            SetInsight(pnlSentiment, $"{s.PositivePercent:0}% positive from {s.Total:N0} ratings; {s.Negative:N0} negative ({Pct(s.Negative, s.Total)}), {s.Neutral:N0} neutral.");
        });

    private void DrillSentiment(int i)
    {
        AnalyticsFilter f = filter;
        DrillDownDialog.ShowList(Owner, $"{Bands[i]} feedback", $"Feedback rated {(i == 0 ? "4-5" : i == 1 ? "3" : "1-2")} stars, {f.From:MMM d} to {f.To:MMM d, yyyy}  ·  {BranchText}",
            () => service.GetConcerns(ratingBand: Bands[i], from: f.From, toExclusive: f.ToExclusive, branchId: f.BranchId));
    }

    // ---- 5. Complaints per Category ---------------------------------------------------------------

    private Task LoadComplaints(AnalyticsFilter f) =>
        LoadGraph(pnlComplaints, () => service.GetComplaintsByCategory(f), list =>
        {
            categories = list;
            chartComplaints.SetData(list.Select(c => c.Name), [new ChartSeries("Complaints", Ui.CocoaBrown, list.Select(c => (decimal?)c.Value).ToArray())]);
            chartData[pnlComplaints] = list.Select(c => (c.Name, "Complaints", c.Value)).ToList();
            decimal total = list.Sum(c => c.Value);
            if (total == 0) { SetInsight(pnlComplaints, "No complaints in this period. Nice!"); return; }
            NamedValue top = list[0];
            SetInsight(pnlComplaints, $"Complaints are highest in {top.Name} ({Pct(top.Value, total)}, {top.Value:N0} of {total:N0})" +
                                      (list.Count > 1 ? $", then {list[1].Name} ({Pct(list[1].Value, total)})." : "."));
        });

    private void DrillCategory(int i)
    {
        if (i >= categories.Count) return;
        string category = categories[i].Name;
        AnalyticsFilter f = filter;
        DrillDownDialog.ShowList(Owner, $"Complaints: {category}", $"Complaints in {category}, {f.From:MMM d} to {f.To:MMM d, yyyy}  ·  {BranchText}",
            () => service.GetConcerns("Complaint", category: category, from: f.From, toExclusive: f.ToExclusive, branchId: f.BranchId));
    }

    // ---- 6. Customer Retention (new vs returning) -------------------------------------------------

    private Task LoadRetention(AnalyticsFilter f)
    {
        TimeGrouping g = retentionGrouping;
        pnlRetention.Title = $"Customer Retention ({(g == TimeGrouping.Month ? "monthly" : "weekly")})";
        return LoadGraph(pnlRetention, () => service.GetRetention(f, g), list =>
        {
            retentionBuckets = list;
            string[] labels = list.Select(b => (g == TimeGrouping.Week ? "Wk " : "") + BucketLabel(AnalyticsService.BucketStart(b.Start, g), g)).ToArray();
            chartRetention.SetData(labels,
            [
                new ChartSeries("Returning", Ui.DarkChocolate, list.Select(b => (decimal?)b.Returning).ToArray()),
                new ChartSeries("New", Ui.SandBeige, list.Select(b => (decimal?)b.NewCustomers).ToArray()),
            ]);
            chartData[pnlRetention] = [.. list.Select((b, i) => (labels[i], "Returning", (decimal)b.Returning)), .. list.Select((b, i) => (labels[i], "New", (decimal)b.NewCustomers))];
            int returning = list.Sum(b => b.Returning), fresh = list.Sum(b => b.NewCustomers);
            if (returning + fresh == 0) { SetInsight(pnlRetention, "No registered customers ordered in this period (walk-ins aren't counted)."); return; }
            SetInsight(pnlRetention, $"{Pct(returning, returning + fresh)} of active customers were returning ({returning:N0} returning vs {fresh:N0} new, counted per {(g == TimeGrouping.Month ? "month" : "week")}).");
        });
    }

    private void DrillRetention(int i)
    {
        if (i >= retentionBuckets.Count) return;
        RetentionBucket b = retentionBuckets[i];
        AnalyticsFilter f = filter;
        DateTime trueStart = AnalyticsService.BucketStart(b.Start, retentionGrouping);
        DrillDownDialog.ShowList(Owner, $"Customers: {(retentionGrouping == TimeGrouping.Week ? "week of " : "")}{BucketLabel(trueStart, retentionGrouping)}",
            $"Customers with a paid order {b.Start:MMM d} to {b.End.AddDays(-1):MMM d, yyyy}: New = first order ever in this {(retentionGrouping == TimeGrouping.Month ? "month" : "week")}, Returning = ordered before  ·  {BranchText}",
            () => service.GetRetentionCustomers(trueStart, b.Start, b.End, f.BranchId));
    }

    // ---- Export -----------------------------------------------------------------------------------

    private void ExportPng(SectionPanel panel)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "PNG image (*.png)|*.png", FileName = $"BrewHaven-{new string(panel.Title.Where(char.IsLetterOrDigit).ToArray())}-{DateTime.Now:yyyyMMdd}.png",
        };
        if (dialog.ShowDialog(Owner) != DialogResult.OK) return;
        try
        {
            using Bitmap bmp = panel.RenderToBitmap();   // title, chart, legend and insight line
            bmp.Save(dialog.FileName, ImageFormat.Png);
        }
        catch (Exception ex) { MessageBox.Show($"Could not save the image.\n{ex.Message}", "Export", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void BtnExportInsights_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV file (*.csv)|*.csv", FileName = $"BrewHaven-Analytics-{filter.From:yyyyMMdd}-{filter.To:yyyyMMdd}.csv",
        };
        if (dialog.ShowDialog(Owner) != DialogResult.OK) return;
        static string Csv(string v) => v.Contains(',') || v.Contains('"') || v.Contains('\n') ? $"\"{v.Replace("\"", "\"\"")}\"" : v;
        var sb = new StringBuilder();
        sb.AppendLine("Brew Haven - Analytics");
        sb.AppendLine(Csv(lblRange.Text));
        sb.AppendLine();
        sb.AppendLine("Graph,Insight");
        foreach (SectionPanel p in Panels) sb.AppendLine($"{Csv(p.Title)},{Csv(insights.GetValueOrDefault(p, "-"))}");
        sb.AppendLine();
        sb.AppendLine("Graph,Label,Series,Value");
        foreach (SectionPanel p in Panels)
            foreach (var (label, series, value) in chartData.GetValueOrDefault(p, []))
                sb.AppendLine($"{Csv(p.Title)},{Csv(label)},{Csv(series)},{value.ToString(CultureInfo.InvariantCulture)}");
        try
        {
            File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show("The insights and graph data were exported.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Could not save the file.\n{ex.Message}", "Export", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
