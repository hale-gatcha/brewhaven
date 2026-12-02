using System.Data;

namespace BrewHaven.WinForms.Forms.Feedback;

/// <summary>
/// Admin page "Customer Feedback": checks and manages the concerns Staff logged. No Create (Admins don't input concerns).
/// Search + Type / Status / Category / Branch / Date From-To filters; per-row View, Manage and Archive (archived entries
/// move to the Archive page, where they can be restored).
/// </summary>
public partial class FeedbackListForm : Form, IFilterablePage
{
    private readonly FeedbackService service = new();
    private DataTable table = new();
    private bool loading = true;

    public FeedbackListForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvFeedback);
        cboType.SelectedIndex = 0; cboStatus.SelectedIndex = 0; cboCategory.SelectedIndex = 0;
        dtpFrom.Value = DateTime.Today.AddDays(-30); dtpTo.Value = DateTime.Today;
        dtpFrom.Checked = dtpTo.Checked = false;   // unticked = no date limit
    }

    /// <summary>Opened from an Admin dashboard KPI: starts filtered to one Type, with a removable chip.</summary>
    public void ApplyFilter(PageFilter filter)
    {
        if (filter.Kind != PageFilter.ConcernType || filter.Value is null) return;
        int index = cboType.Items.IndexOf(filter.Value);
        if (index <= 0) return;
        cboType.SelectedIndex = index;   // before Load: the first query already uses it
        FilterChipBar.Show(this, filter.ChipText, () => cboType.SelectedIndex = 0);
    }

    private void FeedbackListForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadBranches();
        loading = false;
        LoadData();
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
        }
        catch (Exception ex) { MessageBox.Show($"Could not load branches.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private ConcernFilter CurrentFilter() => new()
    {
        From = dtpFrom.Checked ? dtpFrom.Value.Date : null,
        To = dtpTo.Checked ? dtpTo.Value.Date : null,
        BranchId = Convert.ToInt32(cboBranch.SelectedValue ?? 0),
        Type = cboType.SelectedIndex > 0 ? cboType.Text : null,
        Status = cboStatus.SelectedIndex > 0 ? cboStatus.Text : null,
        Category = cboCategory.SelectedIndex > 0 ? cboCategory.Text : null,
    };

    private void Filter_Changed(object sender, EventArgs e) => LoadData();

    private void LoadData()
    {
        if (loading) return;
        if (dtpFrom.Checked && dtpTo.Checked && dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'To' must be on or after 'From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            table = service.GetConcerns(CurrentFilter());
            dgvFeedback.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load concerns.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        string filter = Ui.ContainsFilter(txtSearch.Text, "Subject", "Customer", "Branch", "Type", "Category", "Status");
        try { table.DefaultView.RowFilter = filter; } catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} entries";
    }

    private void DgvFeedback_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvFeedback.Columns;
        foreach (string hidden in new[] { "FeedbackId", "IsArchived" }) if (c.Contains(hidden)) c[hidden]!.Visible = false;
        (string Name, string Header, float Weight)[] layout =
        [
            ("DateSubmitted", "DATE", 85), ("Branch", "BRANCH", 95), ("Customer", "CUSTOMER", 105), ("Type", "TYPE", 70),
            ("Category", "CATEGORY", 95), ("Subject", "SUBJECT", 200), ("Rating", "RATING", 50), ("Status", "STATUS", 80)
        ];
        foreach (var (name, header, weight) in layout) if (c.Contains(name)) { c[name]!.HeaderText = header; c[name]!.FillWeight = weight; }
        if (c.Contains("DateSubmitted")) c["DateSubmitted"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (c.Contains("Rating")) c["Rating"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    private void DgvFeedback_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        DataGridViewColumn column = dgvFeedback.Columns[e.ColumnIndex];
        if (column == colView) ViewRow(e.RowIndex);
        else if (column == colManage) ManageRow(e.RowIndex);
        else if (column == colArchive) ArchiveRow(e.RowIndex);
    }

    private void DgvFeedback_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && !Ui.IsRowButton(dgvFeedback, e.ColumnIndex)) ViewRow(e.RowIndex);
    }

    private int? RowKey(int rowIndex) => dgvFeedback.Rows[rowIndex].Cells["FeedbackId"].Value as int?;

    private void ViewRow(int rowIndex)
    {
        if (RowKey(rowIndex) is not int id) return;
        DialogResult result;
        using (var details = new FeedbackDetailsDialog(id, canManage: true)) result = details.ShowDialog(Ui.DialogOwner(this));
        if (result == DialogResult.Yes) OpenManage(id);   // "Manage" in the details pop-up
    }

    private void ManageRow(int rowIndex)
    {
        if (RowKey(rowIndex) is int id) OpenManage(id);
    }

    private void OpenManage(int id)
    {
        using var dialog = new ManageConcernDialog(id);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void ArchiveRow(int rowIndex)
    {
        if (RowKey(rowIndex) is not int id) return;
        DataGridViewRow row = dgvFeedback.Rows[rowIndex];
        string label = $"{row.Cells["Type"].Value ?? "Entry"} #{id}: {row.Cells["Subject"].Value}";
        if (!ArchivePrompt.Ask(this, label, out string? reason)) return;
        try
        {
            if (service.Archive(id, reason)) ArchivePrompt.Done(label);
            else ArchivePrompt.NotArchived(label);
            LoadData();
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not archive the entry.", ex); }
    }
}
