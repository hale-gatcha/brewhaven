using System.Data;
using System.Diagnostics;
using System.Drawing;

namespace BrewHaven.WinForms.Forms.Retention;

/// <summary>
/// Manager page "Retention Actions" (own branch). Tab 1 "At-Risk Customers" lists the customers a BI trigger flags, with a
/// Take Action button per row: <b>Inactive</b> (a paid order but none for N+ days, from the sales / retention data) or
/// <b>Low Satisfaction</b> (a complaint or a 1-2 star rating in the last N days, from the Sentiment / Complaints graphs).
/// Tab 2 "Action History" is the read-only audit log of every action with its trigger, reason and computed Outcome
/// (Returned / Pending / No Response), clickable summary figures and Export to CSV.
/// Actions can't be edited or removed. The repository refuses every role except Manager.
/// </summary>
public partial class RetentionActionsPage : Form, IFilterablePage
{
    private readonly RetentionService service = new();
    private List<AtRiskCustomer> atRisk = [];
    private DataTable atRiskTable = new();
    private DataTable historyTable = new();
    private string? outcomeFilter;            // set by clicking a summary figure
    private bool loading = true;
    private bool atRiskBusy, atRiskPending, historyBusy, historyPending;

    private const string Decided = "Decided";   // Returned + No Response (the success-rate base)

    public RetentionActionsPage()
    {
        InitializeComponent();
        tabs.Tabs = ["At-Risk Customers", "Action History"];
        tabs.Glyphs = [Icons.Warning, Icons.History];
        Ui.StyleRowButtons(dgvAtRisk);
        Ui.StyleRowButtons(dgvHistory);
        cboTrigger.Items.AddRange(RetentionRules.TriggerTypes);
        cboTrigger.SelectedIndex = 0;
        numDays.Value = RetentionRules.DefaultInactiveDays;
        cboType.Items.Add("All action types");
        cboType.Items.AddRange(RetentionRules.ActionTypes);
        cboType.SelectedIndex = 0;
        dtpFrom.Value = DateTime.Today.AddDays(-90);
        dtpTo.Value = DateTime.Today;
    }

    /// <summary>Opened from the Manager dashboard's "At-Risk Customers" card (30+ days), with a removable chip.</summary>
    public void ApplyFilter(PageFilter filter)
    {
        if (filter.Kind != PageFilter.AtRisk) return;
        cboTrigger.SelectedItem = RetentionRules.TriggerInactive;
        if (int.TryParse(filter.Value, out int days)) numDays.Value = Math.Clamp(days, (int)numDays.Minimum, (int)numDays.Maximum);
        tabs.SelectedIndex = 0;
        FilterChipBar.Show(this, filter.ChipText, () => numDays.Value = RetentionRules.DefaultInactiveDays);
    }

    private string Trigger => cboTrigger.SelectedItem as string ?? RetentionRules.TriggerInactive;
    private bool LowSatisfaction => Trigger == RetentionRules.TriggerLowSatisfaction;

    private void RetentionActionsPage_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        loading = false;
        _ = LoadAtRiskAsync();
        _ = LoadHistoryAsync();
    }

    private void Tabs_SelectedIndexChanged(object? sender, EventArgs e)
    {
        pnlAtRisk.Visible = tabs.SelectedIndex == 0;
        pnlHistory.Visible = tabs.SelectedIndex == 1;
        if (pnlHistory.Visible) ApplyHistoryMinWidths();
    }

    // ================================================================================================
    // Tab 1: At-Risk Customers
    // ================================================================================================

    private void NumDays_ValueChanged(object? sender, EventArgs e) => _ = LoadAtRiskAsync();

    /// <summary>Switching the trigger changes what the days box means and resets it to that trigger's default.</summary>
    private void CboTrigger_SelectedIndexChanged(object? sender, EventArgs e)
    {
        lblDays.Text = LowSatisfaction ? "IN THE LAST (DAYS)" : "INACTIVE FOR (DAYS)";
        int defaultDays = LowSatisfaction ? RetentionRules.DefaultSatisfactionDays : RetentionRules.DefaultInactiveDays;
        if (numDays.Value != defaultDays) numDays.Value = defaultDays;   // ValueChanged reloads
        else _ = LoadAtRiskAsync();
    }

    private void BtnRefresh_Click(object? sender, EventArgs e) => _ = LoadAtRiskAsync();

    private async Task LoadAtRiskAsync()
    {
        if (loading) return;
        if (atRiskBusy) { atRiskPending = true; return; }   // reload once more when the current one finishes
        atRiskBusy = true;
        int days = (int)numDays.Value;
        string trigger = Trigger;
        lblAtRiskCount.Text = "Loading...";
        try
        {
            List<AtRiskCustomer> list = await Task.Run(() => service.GetFlaggedCustomers(trigger, days));
            if (IsDisposed) return;
            if (trigger != Trigger) return;   // the trigger changed while loading; that reload will fill the grid
            atRisk = list;
            atRiskTable = ToTable(list);
            dgvAtRisk.DataSource = atRiskTable;
            lblAtRiskInfo.Text = trigger == RetentionRules.TriggerLowSatisfaction
                ? $"Customers who filed a complaint or gave a 1-{RetentionRules.LowRatingMax} star rating at your branch in the last {days} days " +
                  "(the Negative side of the Sentiment and Complaints graphs), most concerns first. Take Action records what you did and why."
                : $"Customers with at least one paid order at your branch and no paid order anywhere for {days}+ days, most inactive first. " +
                  "Take Action records what you did and why.";
            ApplyAtRiskSearch();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            if (IsDisposed) return;
            dgvAtRisk.DataSource = null;
            ShowStatus(lblAtRiskStatus, ex is UnauthorizedAccessException ? ex.Message : $"Unable to load at-risk customers. {ex.Message}", Ui.TrendDown);
            lblAtRiskCount.Text = "";
        }
        finally
        {
            atRiskBusy = false;
            if (atRiskPending && !IsDisposed) { atRiskPending = false; _ = LoadAtRiskAsync(); }
        }
    }

    private static DataTable ToTable(List<AtRiskCustomer> list)
    {
        var t = new DataTable();
        t.Columns.Add("CustomerId", typeof(int));
        t.Columns.Add("Code", typeof(string));
        t.Columns.Add("Customer", typeof(string));
        t.Columns.Add("Contact", typeof(string));
        t.Columns.Add("Why Flagged", typeof(string));
        t.Columns.Add("Last Order Date", typeof(DateTime));
        t.Columns.Add("Days Inactive", typeof(int));
        t.Columns.Add("Total Orders", typeof(int));
        t.Columns.Add("Total Spent", typeof(decimal));
        t.Columns.Add("Loyalty Points", typeof(int));
        t.Columns.Add("Last Action", typeof(string));
        foreach (AtRiskCustomer c in list)
            t.Rows.Add(c.CustomerId, c.CustomerCode, c.FullName, c.Contact ?? "-", c.TriggerDetail, c.LastOrderDate, c.DaysInactive, c.TotalOrders, c.TotalSpent,
                c.LoyaltyPoints, c.LastActionDate is DateTime d ? $"{d:MMM d, yyyy} · {c.LastActionType}" : "None");
        return t;
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e) => ApplyAtRiskSearch();

    private void ApplyAtRiskSearch()
    {
        try { atRiskTable.DefaultView.RowFilter = Ui.ContainsFilter(txtSearch.Text, "Code", "Customer", "Contact", "Why Flagged", "Last Action"); }
        catch (Exception) { atRiskTable.DefaultView.RowFilter = ""; }
        int shown = atRiskTable.DefaultView.Count, total = atRiskTable.Rows.Count;
        lblAtRiskCount.Text = $"{total} customer{(total == 1 ? "" : "s")} at risk" + (shown != total ? $" ({shown} shown)" : "");
        if (total == 0) ShowStatus(lblAtRiskStatus, LowSatisfaction
            ? $"No complaints or low ratings from registered customers in the last {numDays.Value} days. Nice!"
            : $"No customers have been inactive for {numDays.Value}+ days. Nice!", Ui.Muted);
        else if (shown == 0) ShowStatus(lblAtRiskStatus, "No at-risk customers match your search.", Ui.Muted);
        else lblAtRiskStatus.Visible = false;
    }

    private void DgvAtRisk_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvAtRisk.Columns;
        foreach (string hidden in new[] { "CustomerId", "Code" }) if (c.Contains(hidden)) c[hidden]!.Visible = false;
        (string Name, float Weight)[] layout =
            [("Customer", 120), ("Contact", 90), ("Why Flagged", 200), ("Last Order Date", 90), ("Days Inactive", 65), ("Total Orders", 60), ("Total Spent", 80), ("Loyalty Points", 65), ("Last Action", 130)];
        foreach (var (name, weight) in layout) if (c.Contains(name)) { c[name]!.HeaderText = name.ToUpperInvariant(); c[name]!.FillWeight = weight; }
        if (c.Contains("Last Order Date")) c["Last Order Date"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (c.Contains("Total Spent")) { c["Total Spent"]!.DefaultCellStyle.Format = "N2"; c["Total Spent"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
        foreach (string n in new[] { "Days Inactive", "Total Orders", "Loyalty Points" }) if (c.Contains(n)) c[n]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    private void DgvAtRisk_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvAtRisk.Columns[e.ColumnIndex] == colTakeAction) TakeAction(e.RowIndex);
    }

    private void DgvAtRisk_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !Ui.IsRowButton(dgvAtRisk, e.ColumnIndex)) TakeAction(e.RowIndex);
    }

    private void TakeAction(int rowIndex)
    {
        if (dgvAtRisk.Rows[rowIndex].Cells["CustomerId"].Value is not int id || atRisk.FirstOrDefault(c => c.CustomerId == id) is not AtRiskCustomer customer) return;
        using var dialog = new ActionDialog(customer);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) != DialogResult.OK) return;
        _ = LoadAtRiskAsync();
        _ = LoadHistoryAsync();
    }

    // ================================================================================================
    // Tab 2: Action History
    // ================================================================================================

    private void HistoryFilter_Changed(object? sender, EventArgs e) => _ = LoadHistoryAsync();

    private async Task LoadHistoryAsync()
    {
        if (loading) return;
        if (dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'To' must be on or after 'From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (historyBusy) { historyPending = true; return; }
        historyBusy = true;
        DateTime from = dtpFrom.Value.Date, to = dtpTo.Value.Date;
        string? type = cboType.SelectedIndex > 0 ? cboType.Text : null;
        lblHistoryCount.Text = "Loading...";
        try
        {
            DataTable t = await Task.Run(() => service.GetHistory(from, to, type));
            if (IsDisposed) return;
            historyTable = t;
            dgvHistory.DataSource = historyTable;
            BuildSummary();
            ApplyHistoryFilters();
            btnExport.Enabled = historyTable.Rows.Count > 0;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);            if (IsDisposed) return;
            dgvHistory.DataSource = null;
            flowSummary.Controls.Clear();
            ShowStatus(lblHistoryStatus, ex is UnauthorizedAccessException ? ex.Message : $"Unable to load the action history. {ex.Message}", Ui.TrendDown);
            lblHistoryCount.Text = "";
        }
        finally
        {
            historyBusy = false;
            if (historyPending && !IsDisposed) { historyPending = false; _ = LoadHistoryAsync(); }
        }
    }

    private int CountOutcome(string outcome) => historyTable.Rows.Cast<DataRow>().Count(r => r["Outcome"] as string == outcome);

    /// <summary>Total, Returned, Pending, No Response and Success Rate. Each figure is clickable and filters the grid.</summary>
    private void BuildSummary()
    {
        int total = historyTable.Rows.Count, returned = CountOutcome(RetentionRules.Returned),
            pending = CountOutcome(RetentionRules.Pending), noResponse = CountOutcome(RetentionRules.NoResponse);
        decimal? rate = RetentionRules.SuccessRate(returned, noResponse);
        (string Text, string? Filter)[] figures =
        [
            ($"Total Actions: {total}", null),
            ($"Returned: {returned}", RetentionRules.Returned),
            ($"Pending: {pending}", RetentionRules.Pending),
            ($"No Response: {noResponse}", RetentionRules.NoResponse),
            ($"Retention Success Rate: {(rate is decimal r ? $"{r:0.#}%" : "-")}", Decided),
        ];
        flowSummary.SuspendLayout();
        foreach (Control old in flowSummary.Controls.Cast<Control>().ToList()) { flowSummary.Controls.Remove(old); old.Dispose(); }
        foreach (var (text, filter) in figures)
        {
            var badge = new KpiBadge(text) { Selected = outcomeFilter == filter && filter is not null, Tag = filter };
            badge.Click += (_, _) => SetOutcomeFilter(filter);
            flowSummary.Controls.Add(badge);
        }
        flowSummary.ResumeLayout(true);
    }

    private void SetOutcomeFilter(string? outcome)
    {
        outcomeFilter = outcome;
        foreach (KpiBadge b in flowSummary.Controls.OfType<KpiBadge>()) b.Selected = outcome is not null && Equals(b.Tag, outcome);
        if (outcome is null) FilterChipBar.Clear(pnlHistory);
        else FilterChipBar.Show(pnlHistory, outcome == Decided ? "Returned + No Response" : outcome, () => SetOutcomeFilter(null));
        ApplyHistoryFilters();
    }

    private void TxtHistorySearch_TextChanged(object? sender, EventArgs e) => ApplyHistoryFilters();

    private void ApplyHistoryFilters()
    {
        var parts = new List<string>();
        string search = Ui.ContainsFilter(txtHistorySearch.Text, "Customer", "Trigger", "Action Type", "Promo / Points", "Reason", "Created By", "Outcome");
        if (search.Length > 0) parts.Add($"({search})");
        if (outcomeFilter == Decided) parts.Add($"Outcome IN ('{RetentionRules.Returned}', '{RetentionRules.NoResponse}')");
        else if (outcomeFilter is not null) parts.Add($"Outcome = '{outcomeFilter}'");
        try { historyTable.DefaultView.RowFilter = string.Join(" AND ", parts); }
        catch (Exception) { historyTable.DefaultView.RowFilter = ""; }
        lblHistoryCount.Text = $"{historyTable.DefaultView.Count} of {historyTable.Rows.Count} actions";
        if (historyTable.Rows.Count == 0) ShowStatus(lblHistoryStatus, "No retention actions in this date range yet.", Ui.Muted);
        else if (historyTable.DefaultView.Count == 0) ShowStatus(lblHistoryStatus, "No actions match these filters.", Ui.Muted);
        else lblHistoryStatus.Visible = false;
    }

    private static readonly (string Name, float Weight, int MinWidth)[] HistoryLayout =
        [("Date", 80, 105), ("Customer", 105, 110), ("Trigger", 165, 120), ("Action Type", 105, 105), ("Promo / Points", 95, 95),
         ("Reason", 190, 120), ("Created By", 90, 90), ("Outcome", 80, 110)];

    private void DgvHistory_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvHistory.Columns;
        foreach (string hidden in new[] { "ActionId", "Returned On" }) if (c.Contains(hidden)) c[hidden]!.Visible = false;   // Returned On: in the details pop-up
        foreach (var (name, weight, _) in HistoryLayout)
            if (c.Contains(name)) { c[name]!.HeaderText = name.ToUpperInvariant(); c[name]!.FillWeight = weight; }
        if (c.Contains("Date")) c["Date"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        ApplyHistoryMinWidths();
    }

    /// <summary>
    /// Minimum column widths, applied only while the grid is on screen: setting MinimumWidth on a hidden Fill-mode grid
    /// throws inside WinForms (DataGridViewBand.Thickness). The history reloads while hidden after Take Action, so this runs
    /// again when the Action History tab is shown.
    /// </summary>
    private void ApplyHistoryMinWidths()
    {
        if (!dgvHistory.Visible || !dgvHistory.IsHandleCreated) return;
        var c = dgvHistory.Columns;
        foreach (var (name, _, min) in HistoryLayout)
            if (c.Contains(name) && c[name]!.MinimumWidth != min) c[name]!.MinimumWidth = min;
    }

    /// <summary>Outcome text in green / gray / red (the only non-palette colours, used for status like the trends).</summary>
    private void DgvHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvHistory.Columns[e.ColumnIndex].DataPropertyName != "Outcome" || e.CellStyle is null) return;
        e.CellStyle.ForeColor = (e.Value as string) switch
        {
            RetentionRules.Returned => Ui.TrendUp,
            RetentionRules.NoResponse => Ui.TrendDown,
            _ => Ui.TrendFlat,
        };
        e.CellStyle.Font = Ui.BodyBold;
    }

    private void DgvHistory_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvHistory.Columns[e.ColumnIndex] == colView) ViewAction(e.RowIndex);
    }

    private void DgvHistory_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !Ui.IsRowButton(dgvHistory, e.ColumnIndex)) ViewAction(e.RowIndex);
    }

    private void ViewAction(int rowIndex)
    {
        if (dgvHistory.Rows[rowIndex].Cells["ActionId"].Value is not int id) return;
        using var details = new ActionDetailsDialog(id);
        details.ShowDialog(Ui.DialogOwner(this));
    }

    private void BtnExport_Click(object? sender, EventArgs e) => new GridReport
    {
        Title = "Retention Actions - Action History",
        Filters = $"{dtpFrom.Value:MMM d, yyyy} to {dtpTo.Value:MMM d, yyyy}  |  {cboType.Text}" + (outcomeFilter is null ? "" : $"  |  Outcome: {outcomeFilter}"),
        SummaryLines = flowSummary.Controls.OfType<KpiBadge>().Select(b => b.Text).ToList(),
        Sections = [("Actions", dgvHistory)],
    }.ExportCsv(Ui.DialogOwner(this), $"BrewHaven-RetentionActions-{dtpFrom.Value:yyyyMMdd}-{dtpTo.Value:yyyyMMdd}.csv");

    private static void ShowStatus(Label label, string text, Color color)
    {
        label.Text = text; label.ForeColor = color; label.Visible = true;
    }
}
