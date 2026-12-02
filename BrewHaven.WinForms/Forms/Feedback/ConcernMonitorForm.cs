using System.Data;
using System.Drawing;

namespace BrewHaven.WinForms.Forms.Feedback;

/// <summary>
/// Manager page "Customer Feedback" (monitoring only: no Create, Edit or Remove).
/// Summary cards, insights on what to improve (concerns per category with bars, average rating per category and branch,
/// top 5 complaint categories, unresolved concerns older than 3 days, weekly / monthly trend) and a read-only list of
/// all concerns. Filters: Date From/To (last 30 days by default), Branch (locked to the Manager's own), Type, Category.
/// Export to CSV and Print cover every section.
/// </summary>
public partial class ConcernMonitorForm : Form
{
    private readonly FeedbackService service = new();
    private ConcernSummary summary = new();
    private bool loading = true;
    private (string Label, string RowFilter)? cardFilter;   // set by clicking a summary card

    private static readonly Dictionary<string, string> Headers = new()
    {
        ["DateSubmitted"] = "DATE", ["AverageRating"] = "AVG RATING", ["OpenComplaints"] = "OPEN COMPLAINTS",
        ["DaysOpen"] = "DAYS OPEN", ["Percentage"] = "%",
    };

    public ConcernMonitorForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvNeedsAttention);
        Ui.StyleRowButtons(dgvConcerns);
        dtpFrom.Value = DateTime.Today.AddDays(-30); dtpTo.Value = DateTime.Today;
        cboType.SelectedIndex = 0; cboCategory.SelectedIndex = 0; cboTrend.SelectedIndex = 0;
        dgvCategory.DataBindingComplete += (_, _) => colBar.DisplayIndex = dgvCategory.Columns.Count - 1;
        WireSummaryCards();
    }

    /// <summary>Every summary card is clickable: it filters the "All concerns" list below (with a removable chip) and scrolls to it.</summary>
    private void WireSummaryCards()
    {
        (CardPanel Card, string Label, string Filter)[] cards =
        [
            (pnlTotalCard, "All concerns", ""),
            (pnlOpenCard, "Open", "Status = 'Open'"),
            (pnlInProgressCard, "In Progress", "Status = 'In Progress'"),
            (pnlDoneCard, "Resolved / Closed", "Status IN ('Resolved', 'Closed')"),
            (pnlRatingCard, "Rated feedback", "Type = 'Feedback' AND Rating IS NOT NULL"),
            (pnlRateCard, "Resolved / Closed", "Status IN ('Resolved', 'Closed')"),
            (pnlDaysCard, "Resolved / Closed", "Status IN ('Resolved', 'Closed')"),
        ];
        foreach (var (card, label, filter) in cards)
            ClickableCards.Attach(card, $"View details: {label.ToLowerInvariant()} in the list below", () => ApplyCardFilter(label, filter));
    }

    private void ApplyCardFilter(string label, string filter)
    {
        cardFilter = filter.Length == 0 ? null : (label, filter);
        ApplyConcernFilter();
        pnlScroller.ScrollControlIntoView(pnlConcernsCard);
    }

    private void ApplyConcernFilter()
    {
        if (dgvConcerns.DataSource is not DataTable t) return;
        try { t.DefaultView.RowFilter = cardFilter?.RowFilter ?? ""; } catch (Exception) { t.DefaultView.RowFilter = ""; }
        if (cardFilter is { } f) FilterChipBar.Show(pnlConcernsCard, f.Label, () => { cardFilter = null; ApplyConcernFilter(); });
        else FilterChipBar.Clear(pnlConcernsCard);
    }

    private void ConcernMonitorForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadBranches();
        loading = false;
        RefreshAll();
    }

    private void LoadBranches()
    {
        try
        {
            DataTable branches = service.GetBranches();
            bool isManager = FeedbackService.CurrentRoleIs("Manager");
            if (!isManager)
            {
                DataRow all = branches.NewRow(); all["BranchId"] = 0; all["BranchName"] = "All branches";
                branches.Rows.InsertAt(all, 0);
            }
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = branches;
            cboBranch.Enabled = !isManager;   // Manager: own branch only
            if (isManager && branches.Rows.Count == 0)
            {
                lblNotice.Text = "Your account isn't assigned to a branch, so there is nothing to monitor. Ask an Admin to set your branch.";
                lblNotice.Visible = true;
            }
        }
        catch (Exception ex) { MessageBox.Show($"Could not load branches.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private ConcernFilter CurrentFilter() => new()
    {
        From = dtpFrom.Value.Date,
        To = dtpTo.Value.Date,
        BranchId = Convert.ToInt32(cboBranch.SelectedValue ?? 0),
        Type = cboType.SelectedIndex > 0 ? cboType.Text : null,
        Category = cboCategory.SelectedIndex > 0 ? cboCategory.Text : null,
    };

    private void Filter_Changed(object sender, EventArgs e) => RefreshAll();

    private void BtnRefresh_Click(object sender, EventArgs e) => RefreshAll();

    private void RefreshAll()
    {
        if (loading) return;
        if (dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'To' must be on or after 'From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            Cursor = Cursors.WaitCursor;
            ConcernFilter filter = CurrentFilter();
            summary = service.GetSummary(filter);
            lblTotal.Text = summary.Total.ToString("N0");
            lblOpen.Text = summary.Open.ToString("N0");
            lblInProgress.Text = summary.InProgress.ToString("N0");
            lblDone.Text = summary.ResolvedOrClosed.ToString("N0");
            lblAvgRating.Text = summary.AverageRating is decimal r ? $"{r:0.00} / 5" : "-";
            lblResolutionRate.Text = $"{summary.ResolutionRate:0.#}%";
            lblAvgDays.Text = summary.AverageResolutionDays is decimal d ? $"{d:0.#} days" : "-";

            dgvCategory.DataSource = service.GetCategoryBreakdown(filter);
            dgvTopComplaints.DataSource = service.GetTopComplaintCategories(filter);
            dgvRatingCategory.DataSource = service.GetRatingByCategory(filter);
            dgvRatingBranch.DataSource = service.GetRatingByBranch(filter);
            dgvNeedsAttention.DataSource = service.GetNeedsAttention(filter);
            dgvTrend.DataSource = service.GetTrend(filter, monthly: cboTrend.Text == "Monthly");
            dgvConcerns.DataSource = service.GetMonitorList(filter);
            ApplyConcernFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load the monitoring data.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { Cursor = Cursors.Default; }
    }

    private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var grid = (DataGridView)sender;
        foreach (DataGridViewColumn column in grid.Columns)
        {
            if (column is DataGridViewButtonColumn || column == colBar) continue;
            column.HeaderText = Headers.TryGetValue(column.DataPropertyName, out var h) ? h : column.DataPropertyName.ToUpperInvariant();
            if (column.ValueType == typeof(int) || column.ValueType == typeof(decimal))
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        var c = grid.Columns;
        foreach (string hidden in new[] { "FeedbackId", "IsArchived" }) if (c.Contains(hidden)) c[hidden]!.Visible = false;
        if (c.Contains("DateSubmitted")) c["DateSubmitted"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (c.Contains("Subject")) c["Subject"]!.FillWeight = 180;
        if (c.Contains("Percentage")) c["Percentage"]!.DefaultCellStyle.Format = "0.0'%'";
        if (c.Contains("AverageRating")) c["AverageRating"]!.DefaultCellStyle.Format = "0.00";
        if (grid == dgvTrend && c.Contains("Period"))
            c["Period"]!.DefaultCellStyle.Format = cboTrend.Text == "Monthly" ? "MMMM yyyy" : "'Week of' MMM d, yyyy";
    }

    /// <summary>Draws the share-of-concerns bar for the category grid (Warm Sand bar scaled to the largest category).</summary>
    private void DgvCategory_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null || dgvCategory.Columns[e.ColumnIndex] != colBar) return;
        e.PaintBackground(e.CellBounds, true);
        if (dgvCategory.DataSource is DataTable t && t.Rows.Count > 0 && dgvCategory.Rows[e.RowIndex].DataBoundItem is DataRowView v)
        {
            decimal max = t.Rows.Cast<DataRow>().Max(r => Convert.ToDecimal(r["Percentage"]));
            decimal value = Convert.ToDecimal(v["Percentage"]);
            float width = max <= 0 ? 0 : (float)(value / max) * (e.CellBounds.Width - 16);
            var bar = new RectangleF(e.CellBounds.X + 8, e.CellBounds.Y + 11, Math.Max(width, 3), e.CellBounds.Height - 22);
            var g = e.Graphics; var old = g.SmoothingMode; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = Ui.RoundRect(bar, 4)) using (var brush = new SolidBrush(Ui.WarmSand)) g.FillPath(brush, path);
            g.SmoothingMode = old;
        }
        e.Handled = true;
    }

    private void ConcernGrid_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        var grid = (DataGridView)sender;
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex] is DataGridViewButtonColumn) ViewRow(grid, e.RowIndex);
    }

    private void ConcernGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        var grid = (DataGridView)sender;
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !Ui.IsRowButton(grid, e.ColumnIndex)) ViewRow(grid, e.RowIndex);
    }

    private void ViewRow(DataGridView grid, int rowIndex)
    {
        if (grid.Rows[rowIndex].Cells["FeedbackId"].Value is not int id) return;
        using var details = new FeedbackDetailsDialog(id, canManage: false);   // Manager: read-only, no Manage button
        details.ShowDialog(Ui.DialogOwner(this));
    }

    private void BtnExport_Click(object sender, EventArgs e) =>
        BuildReport().ExportCsv(Ui.DialogOwner(this), $"BrewHaven-ConcernInsights-{dtpFrom.Value:yyyyMMdd}-{dtpTo.Value:yyyyMMdd}.csv");

    private void BtnPrint_Click(object sender, EventArgs e) => BuildReport().Print(Ui.DialogOwner(this));

    private GridReport BuildReport() => new()
    {
        Title = "Customer Concerns Insights",
        Filters = $"{cboBranch.Text}  |  {dtpFrom.Value:MMM d, yyyy} to {dtpTo.Value:MMM d, yyyy}  |  {cboType.Text}  |  {cboCategory.Text}",
        SummaryLines =
        [
            $"Total concerns: {lblTotal.Text}", $"Open: {lblOpen.Text}", $"In progress: {lblInProgress.Text}",
            $"Resolved / closed: {lblDone.Text}", $"Average rating: {lblAvgRating.Text}",
            $"Resolution rate: {lblResolutionRate.Text}", $"Average resolution time: {lblAvgDays.Text}"
        ],
        Sections =
        [
            ("Concerns per category", dgvCategory), ("Top 5 recurring complaint categories", dgvTopComplaints),
            ("Average rating per category", dgvRatingCategory), ("Average rating per branch", dgvRatingBranch),
            ("Needs attention (unresolved, older than 3 days)", dgvNeedsAttention), ($"Trend ({cboTrend.Text.ToLowerInvariant()})", dgvTrend),
            ("All concerns", dgvConcerns)
        ],
    };
}
