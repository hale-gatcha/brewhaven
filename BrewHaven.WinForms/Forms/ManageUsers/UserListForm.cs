using System.Data;

namespace BrewHaven.WinForms.Forms.ManageUsers;

/// <summary>Super Admin / Admin page "Manage Users": accounts with Search, Add User, and per-row Edit / Archive.</summary>
public partial class UserListForm : Form, IFilterablePage
{
    private readonly UserService service = new();
    private DataTable table = new();
    private bool activeOnly;   // set when opened from the Super Admin "Total Users" card

    public UserListForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvUsers);
    }

    /// <summary>Opened from the Super Admin "Total Users" card (which counts active users): only Active users, with a removable chip.</summary>
    public void ApplyFilter(PageFilter filter)
    {
        if (filter.Kind != PageFilter.ActiveUsers) return;
        activeOnly = true;
        FilterChipBar.Show(this, filter.ChipText, () => { activeOnly = false; ApplySearch(); });
    }

    private void UserListForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            table = service.GetList();
            dgvUsers.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load users.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        string search = Ui.ContainsFilter(txtSearch.Text, "FullName", "Username", "Email", "ContactNumber", "Role", "Branch", "Status");
        string active = activeOnly ? "Status = 'Active'" : "";
        try { table.DefaultView.RowFilter = string.Join(" AND ", new[] { search.Length > 0 ? $"({search})" : "", active }.Where(p => p.Length > 0)); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} users";
    }

    private void DgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvUsers.Columns;
        if (c.Contains("UserId")) c["UserId"]!.Visible = false;
        (string Name, string Header, float Weight)[] layout =
        [
            ("FullName", "FULL NAME", 130), ("Username", "USERNAME", 95), ("Email", "EMAIL", 150),
            ("ContactNumber", "CONTACT", 95), ("Role", "ROLE", 85), ("Branch", "BRANCH", 100), ("Status", "STATUS", 70)
        ];
        foreach (var (name, header, weight) in layout)
            if (c.Contains(name)) { c[name]!.HeaderText = header; c[name]!.FillWeight = weight; }
    }

    private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvUsers.Columns[e.ColumnIndex] == colEdit) EditRow(e.RowIndex);
        else if (dgvUsers.Columns[e.ColumnIndex] == colArchive) ArchiveRow(e.RowIndex);
    }

    private void DgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && !Ui.IsRowButton(dgvUsers, e.ColumnIndex)) EditRow(e.RowIndex);
    }

    private void BtnCreate_Click(object sender, EventArgs e)
    {
        using var dialog = new UserDialog();
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void EditRow(int rowIndex)
    {
        if (dgvUsers.Rows[rowIndex].Cells["UserId"].Value is not int id) return;
        using var dialog = new UserDialog(id);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK)
        {
            LoadData();
            TopLevelControl?.Refresh();   // the sidebar user card shows the signed-in user's name
        }
    }

    private void ArchiveRow(int rowIndex)
    {
        DataGridViewRow row = dgvUsers.Rows[rowIndex];
        if (row.Cells["UserId"].Value is not int id) return;
        if (id == Session.CurrentUser?.UserId)
        {
            MessageBox.Show("You can't archive the account you are signed in with.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string role = row.Cells["Role"].Value?.ToString() ?? "";
        if (UserService.AdminRestricted && role is not ("Manager" or "Staff"))
        {
            MessageBox.Show("You can only archive Manager and Staff accounts.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string name = row.Cells["FullName"].Value?.ToString() ?? "this user";
        string username = row.Cells["Username"].Value?.ToString() ?? "";
        string label = $"User: {name} (@{username})";
        if (!ArchivePrompt.Ask(this, label, out string? reason)) return;
        try
        {
            if (service.Archive(id, reason)) ArchivePrompt.Done(label);
            else ArchivePrompt.NotArchived(label);
            LoadData();
        }
        catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException)
        {
            MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not archive the user.", ex); }
    }
}
