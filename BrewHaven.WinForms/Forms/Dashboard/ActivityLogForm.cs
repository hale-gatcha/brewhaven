using System.Data;

namespace BrewHaven.WinForms.Forms.Dashboard;

/// <summary>
/// Super Admin page "Activity Log" (opened from the dashboard's Recent Activities "View All"): read-only list of
/// ActivityLog entries with a search box and a From / To date filter.
/// </summary>
public partial class ActivityLogForm : Form
{
    private readonly ActivityLogService service = new();
    private DataTable table = new();
    private bool loading = true;

    public ActivityLogForm()
    {
        InitializeComponent();
        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpTo.Value = DateTime.Today;
    }

    private void ActivityLogForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        loading = false;
        LoadData();
    }

    private void Filter_Changed(object sender, EventArgs e) => LoadData();

    private void BtnRefresh_Click(object sender, EventArgs e) => LoadData();

    private void LoadData()
    {
        if (loading) return;
        if (dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'To' must be on or after 'From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            table = service.GetLog(dtpFrom.Value.Date, dtpTo.Value.Date);
            dgvActivity.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the activity log.", ex); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        try { table.DefaultView.RowFilter = Ui.ContainsFilter(txtSearch.Text, "Activity", "Description", "User", "Branch"); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} entries";
    }

    private void DgvActivity_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvActivity.Columns;
        if (c.Contains("Id")) c["Id"]!.Visible = false;
        (string Name, string Header, float Weight)[] layout =
            [("Date", "DATE / TIME", 95), ("Activity", "ACTIVITY", 90), ("Description", "DESCRIPTION", 240), ("User", "USER", 100), ("Branch", "BRANCH", 90)];
        foreach (var (name, header, weight) in layout) if (c.Contains(name)) { c[name]!.HeaderText = header; c[name]!.FillWeight = weight; }
        if (c.Contains("Date")) c["Date"]!.DefaultCellStyle.Format = "MMM d, yyyy  h:mm tt";
    }
}
