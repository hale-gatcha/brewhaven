using System.Data;

namespace BrewHaven.WinForms.Forms.Inventory;

/// <summary>
/// Manager page "Inventory": Search, Category / Branch / Low-stock filters and Create; per-row Stock In, Stock Out, Edit and
/// Archive (own branch only). A "Stock Status" column shows Low Stock / Out of Stock (no row colours), plus a low-stock count.
/// </summary>
public partial class InventoryListForm : Form, IFilterablePage
{
    private readonly InventoryService service = new();
    private DataTable table = new();
    private bool refilling;

    public InventoryListForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvInventory);
    }

    /// <summary>Opened from the Manager's "Inventory Low" card: only low-stock items, with a removable chip.</summary>
    public void ApplyFilter(PageFilter filter)
    {
        if (filter.Kind != PageFilter.LowStock) return;
        chkLowStock.Checked = true;
        FilterChipBar.Show(this, filter.ChipText, () => chkLowStock.Checked = false);
    }

    private void InventoryListForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            table = service.GetList();
            dgvInventory.DataSource = table;
            refilling = true;
            RefillFilter(cboCategory, "All categories", "Category");
            RefillFilter(cboBranch, "All branches", "Branch");
            refilling = false;
            ApplyFilters();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load inventory.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { refilling = false; }
    }

    /// <summary>Fills a filter combo with "All" + the distinct values of a column, keeping the current choice.</summary>
    private void RefillFilter(ComboBox combo, string allText, string column)
    {
        string current = combo.Text;
        combo.Items.Clear(); combo.Items.Add(allText);
        foreach (string v in table.Rows.Cast<DataRow>().Select(r => r[column] as string ?? "").Where(v => v.Length > 0).Distinct().OrderBy(v => v))
            combo.Items.Add(v);
        int keep = combo.Items.IndexOf(current);
        combo.SelectedIndex = keep >= 0 ? keep : 0;
    }

    private void Filters_Changed(object sender, EventArgs e)
    {
        if (!refilling) ApplyFilters();
    }

    private void ApplyFilters()
    {
        var parts = new List<string>();
        string search = Ui.ContainsFilter(txtSearch.Text, "Item", "Category", "Supplier", "Menu Item", "Branch", "Stock Status");
        if (search.Length > 0) parts.Add($"({search})");
        if (cboCategory.SelectedIndex > 0) parts.Add($"Category = '{cboCategory.Text.Replace("'", "''")}'");
        if (cboBranch.SelectedIndex > 0) parts.Add($"Branch = '{cboBranch.Text.Replace("'", "''")}'");
        if (chkLowStock.Checked) parts.Add("Low = 1");
        try { table.DefaultView.RowFilter = string.Join(" AND ", parts); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }

        // Low-stock count for the current branch filter (independent of the search / low-only filters).
        int low = table.Rows.Cast<DataRow>().Count(r => (int)r["Low"] == 1 && (cboBranch.SelectedIndex <= 0 || r["Branch"] as string == cboBranch.Text));
        lblLowStock.Text = low == 0 ? "No low-stock items" : $"{low} low-stock item{(low == 1 ? "" : "s")}";
    }

    private void DgvInventory_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvInventory.Columns;
        foreach (string hidden in new[] { "InventoryId", "Low" }) if (c.Contains(hidden)) c[hidden]!.Visible = false;
        if (c.Contains("Unit Cost")) { c["Unit Cost"]!.DefaultCellStyle.Format = "N2"; c["Unit Cost"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
        foreach (string n in new[] { "Quantity", "Reorder Level" }) if (c.Contains(n)) c[n]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        if (c.Contains("Updated")) c["Updated"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (c.Contains("Item")) c["Item"]!.FillWeight = 140;
        foreach (DataGridViewColumn col in c) if (col is not DataGridViewButtonColumn) col.HeaderText = col.HeaderText.ToUpperInvariant();
    }

    private void DgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
        if (row.Cells["InventoryId"].Value is not int id) return;
        DataGridViewColumn column = dgvInventory.Columns[e.ColumnIndex];
        if (column == colStockIn) MoveStock(row, id, stockIn: true);
        else if (column == colStockOut) MoveStock(row, id, stockIn: false);
        else if (column == colEdit) OpenDialog(id);
        else if (column == colArchive) ArchiveRow(row, id);
    }

    private void DgvInventory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && !Ui.IsRowButton(dgvInventory, e.ColumnIndex) && dgvInventory.Rows[e.RowIndex].Cells["InventoryId"].Value is int id) OpenDialog(id);
    }

    private void BtnCreate_Click(object sender, EventArgs e) => OpenDialog(null);

    private void OpenDialog(int? inventoryId)
    {
        using var dialog = new InventoryDialog(inventoryId);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void MoveStock(DataGridViewRow row, int id, bool stockIn)
    {
        string item = row.Cells["Item"].Value?.ToString() ?? "";
        int quantity = row.Cells["Quantity"].Value is int q ? q : 0;
        string unit = row.Cells["Unit"].Value?.ToString() ?? "";
        if (!stockIn && quantity <= 0)
        {
            MessageBox.Show($"{item} is out of stock, so nothing can be taken out.", "Stock Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new StockMovementDialog(id, item, quantity, unit, stockIn);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void ArchiveRow(DataGridViewRow row, int id)
    {
        string label = $"Inventory item: {row.Cells["Item"].Value} ({row.Cells["Branch"].Value})";
        if (!ArchivePrompt.Ask(this, label, out string? reason)) return;
        try
        {
            if (service.Archive(id, reason)) ArchivePrompt.Done(label);
            else ArchivePrompt.NotArchived(label);
            LoadData();
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not archive the item.", ex); }
    }
}
