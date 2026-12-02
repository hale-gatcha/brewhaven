using System.Data;

namespace BrewHaven.WinForms.Forms.Inventory;

/// <summary>
/// Pop-up for creating ("Save") and editing ("Update") an inventory item. Quantity is set only when creating
/// (recorded as a Stock In movement); afterwards it changes through Stock In / Stock Out.
/// </summary>
public partial class InventoryDialog : Form
{
    private readonly InventoryService service = new();
    private readonly int? inventoryId;
    private int? loadedBranchId, loadedMenuItemId;

    public InventoryDialog() : this(null) { }

    public InventoryDialog(int? inventoryId)
    {
        InitializeComponent();
        this.inventoryId = inventoryId;
        bool editing = inventoryId.HasValue;
        Text = editing ? "Edit Inventory Item" : "Create Inventory Item";
        lblTitle.Text = editing ? "Edit inventory item" : "New inventory item";
        btnSave.Text = editing ? "Update" : "Save";
        lblQuantity.Text = editing ? "QUANTITY (USE STOCK IN / OUT)" : "STARTING QUANTITY";
        numQuantity.Enabled = !editing;
        txtUnit.AutoCompleteCustomSource.AddRange(["pcs", "kg", "g", "L", "ml", "pack", "box", "bottle", "bag", "slice"]);
    }

    private void InventoryDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        bool ok = (inventoryId is null || LoadRecord(inventoryId.Value)) && LoadLookups();
        if (!ok) DialogHelper.CancelAfterLoad(this); else txtItemName.Focus();
    }

    private bool LoadRecord(int id)
    {
        try
        {
            InventoryItem? item = service.Get(id);
            if (item is null)
            {
                MessageBox.Show("This item no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            txtItemName.Text = item.ItemName; txtCategory.Text = item.Category; txtUnit.Text = item.Unit ?? "";
            numQuantity.Value = Math.Clamp(item.Quantity, 0, (int)numQuantity.Maximum);
            numReorder.Value = Math.Clamp(item.ReorderLevel, 0, (int)numReorder.Maximum);
            numUnitCost.Value = item.UnitCost is decimal cost ? Math.Clamp(cost, 0, numUnitCost.Maximum) : 0;
            loadedBranchId = item.BranchId; txtSupplier.Text = item.Supplier ?? ""; loadedMenuItemId = item.MenuItemId;
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the item.", ex); return false; }
    }

    private bool LoadLookups()
    {
        try
        {
            DataTable branches = service.GetBranchOptions(loadedBranchId);
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = branches;
            int? defaultBranch = loadedBranchId ?? Session.CurrentUser?.BranchId;
            if (defaultBranch is int b && branches.Select($"BranchId = {b}").Length > 0) cboBranch.SelectedValue = b;

            DataTable menu = service.GetMenuItemOptions();
            DataRow none = menu.NewRow(); none["MenuItemId"] = 0; none["Name"] = "(Not linked to a menu item)";
            menu.Rows.InsertAt(none, 0);
            cboMenuItem.DisplayMember = "Name"; cboMenuItem.ValueMember = "MenuItemId"; cboMenuItem.DataSource = menu;
            cboMenuItem.SelectedValue = loadedMenuItemId ?? 0;

            txtCategory.AutoCompleteCustomSource.AddRange([.. service.GetCategorySuggestions()]);
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load branches and menu items.", ex); return false; }
    }

    private bool ValidateInputs()
    {
        string name = txtItemName.Text.Trim();
        if (name.Length == 0) return DialogHelper.Invalid("Item name is required.", txtItemName);
        if (txtCategory.Text.Trim().Length == 0) return DialogHelper.Invalid("Category is required.", txtCategory);
        if (txtUnit.Text.Trim().Length == 0) return DialogHelper.Invalid("Unit is required (e.g. pcs, kg, L).", txtUnit);
        if (cboBranch.SelectedValue is null) return DialogHelper.Invalid("Select a branch.", cboBranch);
        try
        {
            if (service.NameExistsInBranch(name, Convert.ToInt32(cboBranch.SelectedValue), inventoryId ?? 0))
                return DialogHelper.Invalid($"\"{name}\" is already in this branch's inventory. Use Stock In to add to it.", txtItemName);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not check for duplicates.", ex); return false; }
        return true;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;   // dialog stays open
        int menuItemId = Convert.ToInt32(cboMenuItem.SelectedValue ?? 0);
        string supplier = txtSupplier.Text.Trim();
        try
        {
            var item = new InventoryItem
            {
                InventoryId = inventoryId ?? 0,
                ItemName = txtItemName.Text.Trim(),
                Category = txtCategory.Text.Trim(),
                Unit = txtUnit.Text.Trim(),
                Quantity = (int)numQuantity.Value,
                ReorderLevel = (int)numReorder.Value,
                UnitCost = numUnitCost.Value > 0 ? numUnitCost.Value : null,
                BranchId = Convert.ToInt32(cboBranch.SelectedValue),
                Supplier = supplier.Length > 0 ? supplier : null,
                MenuItemId = menuItemId == 0 ? null : menuItemId,
            };
            if (!service.Save(item))
            { MessageBox.Show("Nothing was saved: the item no longer exists.", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the item.", ex); }
    }
}
