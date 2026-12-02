using System.Data;

namespace BrewHaven.WinForms.Forms.Reports;

/// <summary>
/// Manager page "View Sales" (read-only): paid / completed sales by Daily (days of the month), Weekly (weeks of the month)
/// or Monthly (months of the year), with totals, Top Selling Items, Promo Usage and Export to CSV.
/// </summary>
public partial class SalesViewForm : Form, IFilterablePage
{
    private readonly ReportService service = new();
    private List<string> totals = [];
    private string rangeText = "";

    public SalesViewForm()
    {
        InitializeComponent();
        cboPeriod.SelectedIndex = 0;
        dtpDate.Value = DateTime.Today;
    }

    /// <summary>Opened from the Manager's "Total Sales" card: the Weekly view of this month, with a removable chip.</summary>
    public void ApplyFilter(PageFilter filter)
    {
        if (filter.Kind != PageFilter.WeeklySales) return;
        cboPeriod.SelectedItem = "Weekly";
        dtpDate.Value = DateTime.Today;
        FilterChipBar.Show(this, filter.ChipText, () => { cboPeriod.SelectedIndex = 0; LoadSales(); });
    }

    private void SalesViewForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadBranches();
        LoadSales();
    }

    private void LoadBranches()
    {
        try
        {
            DataTable branches = service.GetBranches();
            DataRow all = branches.NewRow(); all["BranchId"] = 0; all["BranchName"] = "All branches";
            branches.Rows.InsertAt(all, 0);
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = branches;
            cboBranch.SelectedValue = Session.CurrentUser?.BranchId is int mine && branches.Select($"BranchId = {mine}").Length > 0 ? mine : 0;
        }
        catch (Exception ex) { MessageBox.Show($"Could not load branches.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void BtnView_Click(object sender, EventArgs e) => LoadSales();

    private void LoadSales()
    {
        var (from, to, label) = ReportService.SalesRange(cboPeriod.Text, dtpDate.Value.Date);
        int branchId = Convert.ToInt32(cboBranch.SelectedValue ?? 0);
        try
        {
            DataTable sales = service.GetSalesByPeriod(cboPeriod.Text, from, to, branchId);
            dgvSales.DataSource = sales;
            dgvTopItems.DataSource = service.GetTopItems(from, to, branchId);
            dgvPromoUsage.DataSource = service.GetPromoUsage(from, to, branchId);

            decimal gross = ReportService.Sum(sales, "Gross Sales"), discounts = ReportService.Sum(sales, "Discounts Applied");
            decimal net = ReportService.Sum(sales, "Net Sales"), orders = ReportService.Sum(sales, "Orders");
            totals =
            [
                $"Orders: {orders:N0}", $"Gross sales: PHP {gross:N2}", $"Discounts: PHP {discounts:N2}",
                $"Net sales: PHP {net:N2}", $"Average order: PHP {(orders > 0 ? net / orders : 0):N2}"
            ];
            flowTotals.SuspendLayout(); flowTotals.Controls.Clear();
            foreach (string t in totals) flowTotals.Controls.Add(TotalBadge(t, sales, $"{label}  ·  {cboBranch.Text}"));
            flowTotals.ResumeLayout(true);

            rangeText = $"{label}  ·  {cboBranch.Text}";
            lblRange.Text = rangeText;
            btnExport.Enabled = true;
        }
        catch (Exception ex) { MessageBox.Show($"Could not load sales.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    /// <summary>A clickable total: opens the sales rows behind it (read-only, with search and CSV export).</summary>
    private KpiBadge TotalBadge(string text, DataTable sales, string range)
    {
        var badge = new KpiBadge(text);
        DataTable snapshot = sales.Copy();
        string title = text.Split(':')[0];
        badge.Click += (_, _) => DrillDownDialog.ShowList(Ui.DialogOwner(this), title, $"{cboPeriod.Text} sales behind \"{title}\", {range}", () => snapshot);
        return badge;
    }

    private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var grid = (DataGridView)sender;
        string dateFormat = cboPeriod.Text == "Monthly" ? "MMMM yyyy" : cboPeriod.Text == "Weekly" ? "'Week of' MMM d" : "ddd, MMM d";
        foreach (DataGridViewColumn c in grid.Columns)
        {
            c.HeaderText = c.HeaderText.ToUpperInvariant();
            if (c.ValueType == typeof(decimal)) { c.DefaultCellStyle.Format = "N2"; c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
            else if (c.ValueType == typeof(int)) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            else if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = dateFormat;
        }
    }

    private void BtnExport_Click(object sender, EventArgs e) => new GridReport
    {
        Title = $"{cboPeriod.Text} Sales", Filters = rangeText, SummaryLines = totals,
        Sections = [("Sales", dgvSales), ("Top Selling Items", dgvTopItems), ("Promo Usage", dgvPromoUsage)],
    }.ExportCsv(Ui.DialogOwner(this), $"BrewHaven-Sales-{cboPeriod.Text}-{dtpDate.Value:yyyyMMdd}.csv");
}
