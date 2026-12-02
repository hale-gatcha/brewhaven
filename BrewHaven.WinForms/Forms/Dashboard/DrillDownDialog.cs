using System.Data;
using System.Diagnostics;

namespace BrewHaven.WinForms.Forms.Dashboard;

/// <summary>
/// Read-only pop-up with the records behind a KPI card or a chart element: title, what it shows, a search box,
/// a GridStyler grid, a row count and Export to CSV. The records load in the background (the window never freezes).
/// Optionally, double-clicking a row opens more details (e.g. an order's items and payment).
/// </summary>
public partial class DrillDownDialog : Form
{
    private readonly Func<DataTable>? load;
    private readonly Action<DataRow, IWin32Window>? openRow;
    private DataTable table = new();

    public DrillDownDialog() : this("Details", "", null) { }

    /// <param name="title">e.g. "Total Orders"</param>
    /// <param name="subtitle">What the list contains, e.g. "Paid orders this week · Main Branch"</param>
    /// <param name="load">Runs on a worker thread and returns the rows (role checks happen in the repository).</param>
    /// <param name="openRow">Optional: what double-clicking a row does.</param>
    /// <param name="openRowHint">Shown under the grid when <paramref name="openRow"/> is set.</param>
    public DrillDownDialog(string title, string subtitle, Func<DataTable>? load, Action<DataRow, IWin32Window>? openRow = null, string? openRowHint = null)
    {
        InitializeComponent();
        this.load = load;
        this.openRow = openRow;
        Text = title;
        lblTitle.Text = title;
        lblSubtitle.Text = subtitle;
        lblHint.Text = openRow is null ? "Read-only list. Use Search to narrow it down, or export it to CSV." : openRowHint ?? "Double-click a row for details.";
        btnExport.Enabled = false;
    }

    private async void DrillDownDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        if (load is null) return;
        lblLoading.Text = "Loading..."; lblLoading.ForeColor = Ui.WarmSand; lblLoading.Visible = true; dgvRecords.Visible = false;
        try
        {
            table = await Task.Run(load);
            if (IsDisposed) return;
            dgvRecords.DataSource = table;
            dgvRecords.Visible = true;
            lblLoading.Visible = table.Rows.Count == 0;
            lblLoading.Text = "No records to show for this figure.";
            lblLoading.ForeColor = Ui.Muted;
            btnExport.Enabled = table.Rows.Count > 0;
            ApplySearch();
            txtSearch.Focus();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Drill-down failed: {ex}");
            if (IsDisposed) return;
            lblLoading.Text = ex is UnauthorizedAccessException ? ex.Message : "Unable to load these records.";
            lblLoading.ForeColor = Ui.TrendDown;
        }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        string[] textColumns = table.Columns.Cast<DataColumn>().Where(c => c.DataType == typeof(string)).Select(c => c.ColumnName).ToArray();
        try { table.DefaultView.RowFilter = textColumns.Length == 0 ? "" : Ui.ContainsFilter(txtSearch.Text, textColumns); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count:N0} of {table.Rows.Count:N0} records";
    }

    private void DgvRecords_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (DataGridViewColumn column in dgvRecords.Columns)
        {
            column.HeaderText = column.HeaderText.ToUpperInvariant();
            Type? type = column.ValueType;
            if (type == typeof(decimal)) { column.DefaultCellStyle.Format = "N2"; column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
            else if (type == typeof(int)) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            else if (type == typeof(DateTime))
            {
                // Date-only values (no time part anywhere) are shown without a time.
                bool dateOnly = table.Rows.Cast<DataRow>().All(r => r[column.DataPropertyName] is not DateTime d || d.TimeOfDay == TimeSpan.Zero);
                column.DefaultCellStyle.Format = dateOnly ? "MMM d, yyyy" : "MMM d, yyyy  h:mm tt";
                column.MinimumWidth = dateOnly ? 110 : 165;
            }
            if (column.DataPropertyName is "Subject" or "Description" or "Customer") column.FillWeight = 150;
        }
    }

    private void DgvRecords_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (openRow is null || e.RowIndex < 0 || dgvRecords.Rows[e.RowIndex].DataBoundItem is not DataRowView view) return;
        openRow(view.Row, this);
    }

    private void BtnExport_Click(object sender, EventArgs e) => new GridReport
    {
        Title = lblTitle.Text, Filters = lblSubtitle.Text, SummaryLines = [lblCount.Text], Sections = [(lblTitle.Text, dgvRecords)],
    }.ExportCsv(this, $"BrewHaven-{new string(lblTitle.Text.Where(char.IsLetterOrDigit).ToArray())}-{DateTime.Now:yyyyMMdd-HHmm}.csv");

    // ---- Shortcuts ------------------------------------------------------------------------------------

    /// <summary>Opens a drill-down list modally.</summary>
    public static void ShowList(IWin32Window owner, string title, string subtitle, Func<DataTable> load) =>
        Show(owner, new DrillDownDialog(title, subtitle, load));

    /// <summary>Opens a list of orders; double-clicking one shows its items and payment (read-only).</summary>
    public static void ShowOrders(IWin32Window owner, string title, string subtitle, Func<DataTable> load) =>
        Show(owner, new DrillDownDialog(title, subtitle, load, (row, dialogOwner) =>
        {
            if (row.Table.Columns.Contains("Order #") && row["Order #"] is int orderId)
            {
                using var details = new OrderDetailsDialog(orderId);
                details.ShowDialog(dialogOwner);
            }
        }, "Double-click an order to see its items and payment (read-only)."));

    private static void Show(IWin32Window owner, DrillDownDialog dialog)
    {
        using (dialog) dialog.ShowDialog(owner);
    }
}
