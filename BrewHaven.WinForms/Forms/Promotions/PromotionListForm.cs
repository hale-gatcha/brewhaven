using System.Data;

namespace BrewHaven.WinForms.Forms.Promotions;

/// <summary>Manager page "Manage Promotions": promotions with Search + Create and an Edit button per row (no Remove: set Inactive instead).</summary>
public partial class PromotionListForm : Form, IFilterablePage
{
    private readonly PromotionService service = new();
    private DataTable table = new();
    private string? statusFilter;   // "Active" when opened from the Active Promos card

    public PromotionListForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvPromotions);
    }

    /// <summary>Opened from the Manager's "Active Promos" card: only Active promos, with a removable chip.</summary>
    public void ApplyFilter(PageFilter filter)
    {
        if (filter.Kind != PageFilter.ActivePromos) return;
        statusFilter = "Active";
        FilterChipBar.Show(this, filter.ChipText, () => { statusFilter = null; ApplySearch(); });
    }

    private void PromotionListForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            table = service.GetList();
            dgvPromotions.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load promotions.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        string search = Ui.ContainsFilter(txtSearch.Text, "Name", "Description", "Branch", "Status");
        string status = statusFilter is null ? "" : $"Status = '{statusFilter}'";
        try { table.DefaultView.RowFilter = string.Join(" AND ", new[] { search.Length > 0 ? $"({search})" : "", status }.Where(p => p.Length > 0)); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} promotions";
    }

    private void DgvPromotions_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvPromotions.Columns;
        if (c.Contains("PromotionId")) c["PromotionId"]!.Visible = false;
        foreach (string date in new[] { "Starts", "Ends" }) if (c.Contains(date)) c[date]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (c.Contains("Description")) c["Description"]!.FillWeight = 190;
        if (c.Contains("Points Required")) c["Points Required"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        foreach (DataGridViewColumn col in c) if (col is not DataGridViewButtonColumn) col.HeaderText = col.HeaderText.ToUpperInvariant();
    }

    private void DgvPromotions_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvPromotions.Columns[e.ColumnIndex] == colEdit) EditRow(e.RowIndex);
    }

    private void DgvPromotions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && !Ui.IsRowButton(dgvPromotions, e.ColumnIndex)) EditRow(e.RowIndex);
    }

    private void BtnCreate_Click(object sender, EventArgs e) => OpenDialog(null);

    private void EditRow(int rowIndex)
    {
        if (dgvPromotions.Rows[rowIndex].Cells["PromotionId"].Value is int id) OpenDialog(id);
    }

    private void OpenDialog(int? promotionId)
    {
        using var dialog = new PromotionDialog(promotionId);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }
}
