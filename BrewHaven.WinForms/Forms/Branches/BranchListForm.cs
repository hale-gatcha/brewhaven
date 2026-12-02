using System.Data;

namespace BrewHaven.WinForms.Forms.Branches;

/// <summary>Admin page "Manage Branches": branches with Search + Create and per-row Edit / Archive.</summary>
public partial class BranchListForm : Form
{
    private readonly BranchService service = new();
    private DataTable table = new();

    public BranchListForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvBranches);
    }

    private void BranchListForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            table = service.GetList();
            dgvBranches.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load branches.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        try { table.DefaultView.RowFilter = Ui.ContainsFilter(txtSearch.Text, "BranchName", "Address", "ContactNumber", "Manager", "Status"); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} branches";
    }

    private void DgvBranches_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvBranches.Columns;
        if (c.Contains("BranchId")) c["BranchId"]!.Visible = false;
        (string Name, string Header, float Weight)[] layout =
        [
            ("BranchName", "BRANCH", 120), ("Address", "ADDRESS", 190), ("ContactNumber", "CONTACT", 95),
            ("Manager", "BRANCH MANAGER", 120), ("Users", "USERS", 55), ("Status", "STATUS", 70)
        ];
        foreach (var (name, header, weight) in layout)
            if (c.Contains(name)) { c[name]!.HeaderText = header; c[name]!.FillWeight = weight; }
        if (c.Contains("Users")) c["Users"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    }

    private void DgvBranches_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvBranches.Columns[e.ColumnIndex] == colEdit) EditRow(e.RowIndex);
        else if (dgvBranches.Columns[e.ColumnIndex] == colArchive) ArchiveRow(e.RowIndex);
    }

    private void DgvBranches_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && !Ui.IsRowButton(dgvBranches, e.ColumnIndex)) EditRow(e.RowIndex);
    }

    private void BtnCreate_Click(object sender, EventArgs e)
    {
        using var dialog = new BranchDialog();
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void EditRow(int rowIndex)
    {
        if (dgvBranches.Rows[rowIndex].Cells["BranchId"].Value is not int id) return;
        using var dialog = new BranchDialog(id);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void ArchiveRow(int rowIndex)
    {
        DataGridViewRow row = dgvBranches.Rows[rowIndex];
        if (row.Cells["BranchId"].Value is not int id) return;
        string name = row.Cells["BranchName"].Value?.ToString() ?? "this branch";
        string label = $"Branch: {name}";
        try
        {
            // A branch with active users or data gets a warning first; archiving keeps every link and all history.
            string? warning = service.GetActiveLinks(id) is string linked
                ? $"\"{name}\" still has {linked}.\nArchiving hides the branch from lists and pickers; its users, orders and history stay linked."
                : null;
            if (!ArchivePrompt.Ask(this, label, out string? reason, warning)) return;
            if (service.Archive(id, reason)) ArchivePrompt.Done(label);
            else ArchivePrompt.NotArchived(label);
            LoadData();
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not archive the branch.", ex); }
    }
}
