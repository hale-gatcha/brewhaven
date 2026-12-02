using System.Data;

namespace BrewHaven.WinForms.Forms.Reports;

/// <summary>
/// Admin / Manager page "Reports" (read-only): Sales / Orders / Customer Feedback / Branch Summary, filtered by branch and
/// date range, with a summary strip and Export to CSV / Print. Managers are locked to their own branch.
/// </summary>
public partial class ReportsForm : Form
{
    private readonly ReportService service = new();
    private readonly int? lockedBranchId;
    private string generatedTitle = "", generatedFilters = "";
    private List<string> summaryLines = [];

    public ReportsForm() : this(null) { }

    /// <param name="lockedBranchId">
    /// Manager: their own branch, which can't be changed (pass 0 or less when they have no branch: nothing is shown).
    /// Admin: null, any branch.
    /// </param>
    public ReportsForm(int? lockedBranchId)
    {
        InitializeComponent();
        this.lockedBranchId = lockedBranchId;
        cboReportType.SelectedIndex = 0;
        tabs.Tabs = ["Reports", "Analytics"];
        tabs.Glyphs = [Icons.Reports, Icons.Analytics];
        dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtpTo.Value = DateTime.Today;
    }

    private void ReportsForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadBranches();
        Generate();
    }

    /// <summary>Switches between the report and the six Analytics graphs (which load the first time they're shown).</summary>
    private void Tabs_SelectedIndexChanged(object? sender, EventArgs e)
    {
        pnlReportTab.Visible = tabs.SelectedIndex == 0;
        pnlAnalyticsTab.Visible = tabs.SelectedIndex == 1;
        if (tabs.SelectedIndex == 1) analyticsView.EnsureLoaded();
    }

    private void LoadBranches()
    {
        try
        {
            DataTable branches = service.GetBranches();
            DataRow all = branches.NewRow(); all["BranchId"] = 0; all["BranchName"] = "All branches";
            branches.Rows.InsertAt(all, 0);
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = branches;
            cboBranch.SelectedValue = 0;

            if (lockedBranchId is int locked)
            {
                // Manager: only their own branch.
                if (locked > 0 && branches.Select($"BranchId = {locked}").Length > 0) cboBranch.SelectedValue = locked;
                else
                {
                    btnGenerate.Enabled = false;
                    flowSummary.Controls.Add(new Label
                    {
                        Text = "Your account isn't assigned to a branch, so there are no reports to show. Ask an Admin to set your branch.",
                        AutoSize = true, Font = Ui.BodyBold, ForeColor = Ui.Danger, Margin = new Padding(0, 0, 0, 8)
                    });
                }
                cboBranch.Enabled = false;
            }
        }
        catch (Exception ex) { MessageBox.Show($"Could not load branches.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void BtnGenerate_Click(object sender, EventArgs e) => Generate();

    private void Generate()
    {
        if (!btnGenerate.Enabled) return;   // Manager without a branch
        if (dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'Date To' must be on or after 'Date From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            dtpTo.Focus();
            return;
        }
        string type = cboReportType.Text;
        try
        {
            DataTable data = service.GetReport(type, Convert.ToInt32(cboBranch.SelectedValue ?? 0), dtpFrom.Value.Date, dtpTo.Value.Date);
            dgvReport.DataSource = data;
            generatedTitle = $"{type} Report";
            generatedFilters = $"{cboBranch.Text}  |  {dtpFrom.Value:MMM d, yyyy} to {dtpTo.Value:MMM d, yyyy}";
            summaryLines = ReportService.Summarize(type, data);
            flowSummary.SuspendLayout();
            flowSummary.Controls.Clear();
            foreach (string line in summaryLines) flowSummary.Controls.Add(SummaryBadge(type, line, data));
            flowSummary.ResumeLayout(true);
            btnExport.Enabled = btnPrint.Enabled = data.Rows.Count > 0;
        }
        catch (Exception ex) { MessageBox.Show($"Could not generate the report.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    /// <summary>A clickable total: opens the report rows behind it (e.g. "Pending: 3" shows the 3 pending orders).</summary>
    private KpiBadge SummaryBadge(string type, string line, DataTable data)
    {
        var badge = new KpiBadge(line);
        string title = line.Split(':')[0];
        string filter = ReportService.SummaryRowFilter(type, line);
        var view = new DataView(data) { RowFilter = filter };
        DataTable rows = view.ToTable();
        string subtitle = $"{type} report rows behind \"{title}\"  ·  {generatedFilters}";
        badge.Click += (_, _) =>
        {
            if (rows.Columns.Contains("Order #")) DrillDownDialog.ShowOrders(Ui.DialogOwner(this), title, subtitle, () => rows);
            else DrillDownDialog.ShowList(Ui.DialogOwner(this), title, subtitle, () => rows);
        };
        return badge;
    }

    private void DgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        bool dateOnly = cboReportType.Text == "Sales";
        foreach (DataGridViewColumn column in dgvReport.Columns)
        {
            column.HeaderText = column.HeaderText.ToUpperInvariant();
            Type? valueType = column.ValueType;
            if (valueType == typeof(decimal))
            {
                column.DefaultCellStyle.Format = "N2";
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            else if (valueType == typeof(int)) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            else if (valueType == typeof(DateTime)) column.DefaultCellStyle.Format = dateOnly ? "MMM d, yyyy" : "MMM d, yyyy h:mm tt";
        }
        if (dgvReport.Columns.Contains("Subject")) dgvReport.Columns["Subject"]!.FillWeight = 200;
    }

    private GridReport BuildReport() => new()
    {
        Title = generatedTitle, Filters = generatedFilters, SummaryLines = summaryLines, Sections = [(generatedTitle, dgvReport)],
    };

    private void BtnExport_Click(object sender, EventArgs e) =>
        BuildReport().ExportCsv(Ui.DialogOwner(this), $"BrewHaven-{cboReportType.Text.Replace(" ", "")}-{dtpFrom.Value:yyyyMMdd}-{dtpTo.Value:yyyyMMdd}.csv");

    private void BtnPrint_Click(object sender, EventArgs e) => BuildReport().Print(Ui.DialogOwner(this));
}
