using System.Data;

namespace BrewHaven.WinForms.Forms.Feedback;

/// <summary>
/// Staff page "Customer Concerns": the feedback / inquiries / complaints this Staff user logged for walk-in customers.
/// Search + "Log Concern"; each row has View only (no edit, no remove, no status changes).
/// </summary>
public partial class StaffConcernsForm : Form
{
    private readonly FeedbackService service = new();
    private DataTable table = new();

    public StaffConcernsForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvConcerns);
    }

    private void StaffConcernsForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            table = service.GetMyConcerns();
            dgvConcerns.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load your logged concerns.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        string filter = Ui.ContainsFilter(txtSearch.Text, "Subject", "Customer", "Type", "Category", "Status");
        try { table.DefaultView.RowFilter = filter; } catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} concerns you logged";
    }

    private void DgvConcerns_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvConcerns.Columns;
        foreach (string hidden in new[] { "FeedbackId", "Branch", "IsArchived" }) if (c.Contains(hidden)) c[hidden]!.Visible = false;
        (string Name, string Header, float Weight)[] layout =
        [
            ("DateSubmitted", "DATE", 95), ("Customer", "CUSTOMER", 120), ("Type", "TYPE", 75), ("Category", "CATEGORY", 100),
            ("Subject", "SUBJECT", 190), ("Rating", "RATING", 55), ("Status", "STATUS", 80)
        ];
        foreach (var (name, header, weight) in layout) if (c.Contains(name)) { c[name]!.HeaderText = header; c[name]!.FillWeight = weight; }
        if (c.Contains("DateSubmitted")) c["DateSubmitted"]!.DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
        if (c.Contains("Rating")) c["Rating"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    private void DgvConcerns_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvConcerns.Columns[e.ColumnIndex] == colView) ViewRow(e.RowIndex);
    }

    private void DgvConcerns_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !Ui.IsRowButton(dgvConcerns, e.ColumnIndex)) ViewRow(e.RowIndex);
    }

    private void BtnLogConcern_Click(object sender, EventArgs e)
    {
        using var dialog = new LogConcernDialog();
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void ViewRow(int rowIndex)
    {
        if (dgvConcerns.Rows[rowIndex].Cells["FeedbackId"].Value is not int id) return;
        using var details = new FeedbackDetailsDialog(id, canManage: false);
        details.ShowDialog(Ui.DialogOwner(this));
    }
}
