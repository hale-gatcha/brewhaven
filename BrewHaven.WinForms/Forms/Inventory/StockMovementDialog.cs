namespace BrewHaven.WinForms.Forms.Inventory;

/// <summary>
/// Small pop-up for Stock In / Stock Out: quantity, reason and date. Updates the item's quantity and records a
/// StockMovements row in one transaction. Stock Out can't exceed the quantity on hand.
/// </summary>
public partial class StockMovementDialog : Form
{
    private readonly InventoryService service = new();
    private readonly int inventoryId;
    private readonly bool stockIn;
    private readonly string itemName;

    public StockMovementDialog() : this(0, "", 0, "", true) { }

    public StockMovementDialog(int inventoryId, string itemName, int onHand, string unit, bool stockIn)
    {
        InitializeComponent();
        this.inventoryId = inventoryId; this.stockIn = stockIn; this.itemName = itemName;
        Text = stockIn ? "Stock In" : "Stock Out";
        lblTitle.Text = $"{(stockIn ? "Stock in" : "Stock out")}: {itemName}";
        btnSave.Text = stockIn ? "Add Stock" : "Take Out Stock";
        lblOnHand.Text = $"On hand: {onHand:N0} {unit}".TrimEnd();
        if (!stockIn) numQuantity.Maximum = Math.Max(1, onHand);
        txtReason.AutoCompleteCustomSource.AddRange(stockIn
            ? ["Supplier delivery", "Transfer in", "Return to stock", "Count correction"]
            : ["Used in preparation", "Spoilage", "Wastage", "Transfer out", "Count correction"]);
        txtReason.Text = stockIn ? "Supplier delivery" : "Used in preparation";
        dtpDate.MaxDate = DateTime.Today; dtpDate.Value = DateTime.Today;
    }

    private void StockMovementDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        numQuantity.Select(0, numQuantity.Text.Length);
        numQuantity.Focus();
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        int quantity = (int)numQuantity.Value;
        if (txtReason.Text.Trim().Length == 0) { DialogHelper.Invalid("Enter a reason.", txtReason); return; }
        if (dtpDate.Value.Date > DateTime.Today) { DialogHelper.Invalid("The date can't be in the future.", dtpDate); return; }
        try
        {
            if (service.MoveStock(inventoryId, stockIn, quantity, txtReason.Text.Trim(), dtpDate.Value.Date) is int onHand)
            {
                DialogHelper.Invalid($"Only {onHand:N0} of {itemName} on hand. You can't take out more than that.", numQuantity);
                return;
            }
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not record the stock movement.", ex); }
    }
}
