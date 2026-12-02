using System.Data;

namespace BrewHaven.WinForms.Forms.Subscriptions;

/// <summary>Super Admin / Admin page "Subscription and T&amp;C": plans with Search, Create, and per-row Edit / Archive.</summary>
public partial class SubscriptionListForm : Form
{
    private readonly SubscriptionService service = new();
    private DataTable table = new();

    public SubscriptionListForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvSubscriptions);
    }

    private void SubscriptionListForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            table = service.GetList();
            dgvSubscriptions.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load subscriptions.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        try { table.DefaultView.RowFilter = Ui.ContainsFilter(txtSearch.Text, "Name", "TermsAndConditions", "MonthlyPrice", "Status"); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} plans";
    }

    private void DgvSubscriptions_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvSubscriptions.Columns;
        if (c.Contains("SubscriptionId")) c["SubscriptionId"]!.Visible = false;
        if (c.Contains("TermsAndConditions")) c["TermsAndConditions"]!.Visible = false;
        if (c.Contains("Name")) { c["Name"]!.HeaderText = "PLAN NAME"; c["Name"]!.FillWeight = 120; }
        if (c.Contains("TermsPreview")) { c["TermsPreview"]!.HeaderText = "TERMS & CONDITIONS"; c["TermsPreview"]!.FillWeight = 260; }
        if (c.Contains("MonthlyPrice"))
        {
            c["MonthlyPrice"]!.HeaderText = "MONTHLY PRICE"; c["MonthlyPrice"]!.FillWeight = 90;
            c["MonthlyPrice"]!.DefaultCellStyle.Format = "N2";
            c["MonthlyPrice"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        foreach (string date in new[] { "StartsAt", "EndsAt" })
            if (c.Contains(date)) { c[date]!.DefaultCellStyle.Format = "MMM d, yyyy"; c[date]!.FillWeight = 85; }
        if (c.Contains("StartsAt")) c["StartsAt"]!.HeaderText = "STARTS";
        if (c.Contains("EndsAt")) c["EndsAt"]!.HeaderText = "ENDS";
        if (c.Contains("Status")) { c["Status"]!.HeaderText = "STATUS"; c["Status"]!.FillWeight = 65; }
    }

    private void DgvSubscriptions_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvSubscriptions.Columns[e.ColumnIndex] == colEdit) EditRow(e.RowIndex);
        else if (dgvSubscriptions.Columns[e.ColumnIndex] == colArchive) ArchiveRow(e.RowIndex);
    }

    private void DgvSubscriptions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && !Ui.IsRowButton(dgvSubscriptions, e.ColumnIndex)) EditRow(e.RowIndex);
    }

    private void BtnCreate_Click(object sender, EventArgs e)
    {
        using var dialog = new SubscriptionDialog();
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void EditRow(int rowIndex)
    {
        if (dgvSubscriptions.Rows[rowIndex].Cells["SubscriptionId"].Value is not int id) return;
        using var dialog = new SubscriptionDialog(id);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void ArchiveRow(int rowIndex)
    {
        DataGridViewRow row = dgvSubscriptions.Rows[rowIndex];
        if (row.Cells["SubscriptionId"].Value is not int id) return;
        string label = $"Subscription plan: {row.Cells["Name"].Value}";
        if (!ArchivePrompt.Ask(this, label, out string? reason)) return;
        try
        {
            if (service.Archive(id, reason)) ArchivePrompt.Done(label);
            else ArchivePrompt.NotArchived(label);
            LoadData();
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not archive the subscription plan.", ex); }
    }
}
