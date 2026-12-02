using System.Data;
using System.Diagnostics;

namespace BrewHaven.WinForms.Forms.Archive;

/// <summary>
/// Page "Archive" (Super Admin, Admin, Manager): every archived record the role may see, with Search, Type, Archived From / To
/// and (Super Admin) Tenant filters, a summary line (total + count per type, click a type to filter), and a Restore button per
/// row. Double-click a row for its read-only details. What each role sees and restores is enforced in
/// <see cref="ArchiveRepository"/>; this page only mirrors it.
/// </summary>
public partial class ArchivePage : Form
{
    private const string AllTypes = "All types";
    private const string AllTenants = "All tenants";

    private readonly ArchiveService service = new();
    private readonly bool superAdmin = Session.CurrentUser?.RoleName == RoleGuard.SuperAdmin;
    private DataTable table = new();
    private bool loading = true;
    private bool busy;

    public ArchivePage()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvArchive);
        dtpFrom.Value = DateTime.Today.AddDays(-30); dtpTo.Value = DateTime.Today;
        dtpFrom.Checked = dtpTo.Checked = false;   // unticked = no date limit
        lblTenant.Visible = pnlTenant.Visible = superAdmin;
    }

    private void ArchivePage_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        cboType.Items.Add(AllTypes);
        foreach (string type in ArchiveRules.VisibleTo(Session.CurrentUser?.RoleName ?? "")) cboType.Items.Add(type);
        cboType.SelectedIndex = 0;
        cboTenant.Items.Add(AllTenants);
        cboTenant.SelectedIndex = 0;
        loading = false;
        _ = LoadDataAsync();
    }

    private ArchiveFilter CurrentFilter() => new()
    {
        Type = cboType.SelectedIndex > 0 ? cboType.Text : null,
        From = dtpFrom.Checked ? dtpFrom.Value.Date : null,
        To = dtpTo.Checked ? dtpTo.Value.Date : null,
    };

    private void Filter_Changed(object sender, EventArgs e) => _ = LoadDataAsync();

    private void BtnRefresh_Click(object sender, EventArgs e) => _ = LoadDataAsync();

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();

    private void CboTenant_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

    /// <summary>Reloads off the UI thread (the Super Admin reads every shop's database).</summary>
    private async Task LoadDataAsync()
    {
        if (loading || busy) return;
        if (dtpFrom.Checked && dtpTo.Checked && dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'Archived To' must be on or after 'Archived From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        busy = true;
        Cursor = Cursors.WaitCursor;
        btnRefresh.Enabled = false;
        try
        {
            ArchiveFilter filter = CurrentFilter();
            ArchiveListResult result = await Task.Run(() => service.GetArchived(filter));
            if (IsDisposed) return;
            table = result.Rows;
            dgvArchive.DataSource = table;
            RefillTenants();
            ApplyFilters();
            lblWarnings.Text = result.Warnings.Count == 0 ? "" : "Some shops could not be read: " + string.Join("  ·  ", result.Warnings);
            lblWarnings.Visible = result.Warnings.Count > 0;
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            if (!IsDisposed) DialogHelper.ShowError("Could not load the archive.", ex);
        }
        finally
        {
            busy = false;
            if (!IsDisposed) { Cursor = Cursors.Default; btnRefresh.Enabled = true; }
        }
    }

    /// <summary>Tenant filter options from the loaded rows (Super Admin only), keeping the current choice.</summary>
    private void RefillTenants()
    {
        if (!superAdmin) return;
        string current = cboTenant.Text;
        cboTenant.BeginUpdate();
        cboTenant.Items.Clear();
        cboTenant.Items.Add(AllTenants);
        foreach (string tenant in table.Rows.Cast<DataRow>().Select(r => (string)r["Tenant"]).Distinct().OrderBy(t => t))
            cboTenant.Items.Add(tenant);
        int index = cboTenant.Items.IndexOf(current);
        cboTenant.SelectedIndex = index >= 0 ? index : 0;
        cboTenant.EndUpdate();
    }

    /// <summary>Search + Tenant are applied to the loaded rows; Type and dates reload from the database.</summary>
    private void ApplyFilters()
    {
        var parts = new List<string>();
        string search = Ui.ContainsFilter(txtSearch.Text, "EntityType", "DisplayName", "Tenant", "Branch", "ArchivedBy", "Reason");
        if (search.Length > 0) parts.Add($"({search})");
        if (superAdmin && cboTenant.SelectedIndex > 0) parts.Add($"Tenant = '{cboTenant.Text.Replace("'", "''")}'");
        try { table.DefaultView.RowFilter = string.Join(" AND ", parts); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        BuildSummary();
    }

    /// <summary>"12 archived records:  3 Users · 2 Branches ..." with each type clickable to filter.</summary>
    private void BuildSummary()
    {
        flowSummary.SuspendLayout();
        foreach (Control c in flowSummary.Controls.Cast<Control>().ToList()) { flowSummary.Controls.Remove(c); c.Dispose(); }
        DataView view = table.DefaultView;
        var total = new Label
        {
            Text = $"{view.Count} archived record{(view.Count == 1 ? "" : "s")}" + (view.Count == table.Rows.Count ? "" : $" (of {table.Rows.Count})"),
            AutoSize = true, Font = Ui.BodyBold, ForeColor = Ui.Espresso, Margin = new Padding(0, 6, 12, 8), UseMnemonic = false,
        };
        flowSummary.Controls.Add(total);
        var counts = view.Cast<DataRowView>().GroupBy(r => (string)r["EntityType"]).ToDictionary(g => g.Key, g => g.Count());
        foreach (string type in ArchiveRules.VisibleTo(Session.CurrentUser?.RoleName ?? ""))
        {
            if (!counts.TryGetValue(type, out int n)) continue;
            Label badge = Ui.Badge($"{n} {(n == 1 ? type : ArchiveRules.Plural(type))}");
            badge.Cursor = Cursors.Hand;
            badge.Font = Ui.SmallBold;
            bool selected = cboType.Text == type;
            badge.BackColor = selected ? GridStyler.SelectedBack : Ui.AccentSoft;
            tip.SetToolTip(badge, selected ? "Show all types" : $"Show only archived {ArchiveRules.Plural(type).ToLowerInvariant()}");
            string clicked = type;
            badge.Click += (_, _) =>
            {
                int index = cboType.Items.IndexOf(clicked);
                cboType.SelectedIndex = cboType.SelectedIndex == index ? 0 : index;   // second click clears the filter
            };
            flowSummary.Controls.Add(badge);
        }
        flowSummary.ResumeLayout(true);
    }

    private void DgvArchive_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvArchive.Columns;
        foreach (string hidden in new[] { "EntityId", "TenantId" }) if (c.Contains(hidden)) c[hidden]!.Visible = false;
        if (c.Contains("Tenant")) c["Tenant"]!.Visible = superAdmin;
        (string Name, string Header, float Weight)[] layout =
        [
            ("EntityType", "TYPE", 70), ("DisplayName", "NAME / DESCRIPTION", 210), ("Tenant", "TENANT", 90), ("Branch", "BRANCH", 90),
            ("ArchivedAt", "ARCHIVED DATE", 105), ("ArchivedBy", "ARCHIVED BY", 100), ("Reason", "REASON", 170)
        ];
        foreach (var (name, header, weight) in layout) if (c.Contains(name)) { c[name]!.HeaderText = header; c[name]!.FillWeight = weight; }
        if (c.Contains("ArchivedAt")) c["ArchivedAt"]!.DefaultCellStyle.Format = "MMM d, yyyy  h:mm tt";
    }

    private (string Type, int Id, int TenantId, string Name)? RowKey(int rowIndex)
    {
        if (rowIndex < 0) return null;
        DataGridViewRow row = dgvArchive.Rows[rowIndex];
        return row.Cells["EntityId"].Value is int id && row.Cells["EntityType"].Value is string type && row.Cells["TenantId"].Value is int tenantId
            ? (type, id, tenantId, row.Cells["DisplayName"].Value?.ToString() ?? "")
            : null;
    }

    private void DgvArchive_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex < 0 || RowKey(e.RowIndex) is not { } key) return;
        if (dgvArchive.Columns[e.ColumnIndex] == colRestore) Restore(key.Type, key.Id, key.TenantId, key.Name);
    }

    private void DgvArchive_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (Ui.IsRowButton(dgvArchive, e.ColumnIndex) || RowKey(e.RowIndex) is not { } key) return;
        using var dialog = new ArchiveDetailsDialog(key.Type, key.Id, key.TenantId);
        dialog.ShowDialog(Ui.DialogOwner(this));
    }

    private void Restore(string type, int id, int tenantId, string name)
    {
        if (MessageBox.Show($"Restore this {type.ToLowerInvariant()}?\n\n{name}\n\nIt will show in the normal lists again.", "Confirm Restore",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        try
        {
            Cursor = Cursors.WaitCursor;
            string restored = service.Restore(type, id, tenantId);
            Cursor = Cursors.Default;
            ArchiveNotifier.Raise();
            MessageBox.Show($"{type} restored: {restored}", "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex) { Cursor = Cursors.Default; MessageBox.Show(ex.Message, "Cannot Restore", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (UnauthorizedAccessException ex) { Cursor = Cursors.Default; MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { Cursor = Cursors.Default; DialogHelper.ShowError("Could not restore the record.", ex); }
        _ = LoadDataAsync();
    }
}
