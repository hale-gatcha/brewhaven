using System.Data;

namespace BrewHaven.WinForms.Forms.Orders;

/// <summary>
/// Payment pop-up opened straight from "Place Order" with the cart (nothing is saved before this).
/// Shows the order summary, an optional promo and loyalty-points reward, and Cash / Card / E-Wallet details.
/// "Pay" saves everything in ONE transaction (see OrderRepository.PlaceAndPay). "Cancel" saves nothing.
/// </summary>
public partial class PaymentDialog : Form
{
    private readonly OrderService service = new();
    private readonly OrderDraft draft;

    /// <summary>The saved order's number after DialogResult.OK.</summary>
    public int OrderId { get; private set; }
    /// <summary>Change given (cash) after a successful payment.</summary>
    public decimal ChangeGiven { get; private set; }

    public PaymentDialog() : this(new OrderDraft()) { }

    public PaymentDialog(OrderDraft draft)
    {
        InitializeComponent();
        this.draft = draft;
        int maxHeight = (Screen.PrimaryScreen?.WorkingArea.Height ?? 900) - 60;
        if (ClientSize.Height > maxHeight) { ClientSize = new System.Drawing.Size(ClientSize.Width, maxHeight); tlpFields.AutoScroll = true; }
        cboMethod.SelectedIndex = 0; cboCardType.SelectedIndex = 0; cboProvider.SelectedIndex = 0;
    }

    private void PaymentDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        if (!LoadOptions()) { DialogHelper.CancelAfterLoad(this); return; }
        ShowMethodFields();
        numTendered.Value = Math.Min(numTendered.Maximum, Math.Ceiling(AmountDue()));
    }

    private void PaymentDialog_Shown(object sender, EventArgs e)
    {
        numTendered.Focus();
        numTendered.Select(0, numTendered.Text.Length);
    }

    private bool LoadOptions()
    {
        try
        {
            int items = draft.Lines.Sum(l => l.Qty);
            lblSummary.Text =
                $"{(draft.OrderType == "Dine-In" ? $"Dine-in · Table {draft.TableNumber}" : "Takeout")}  ·  {items} item(s)  ·  {draft.BranchName}\n" +
                $"Customer: {draft.CustomerName}{(draft.CustomerId is null ? "" : $"  ·  {draft.CustomerPoints:N0} points")}";

            var table = new DataTable();
            table.Columns.Add("Item"); table.Columns.Add("Size"); table.Columns.Add("Qty", typeof(int));
            table.Columns.Add("Price", typeof(decimal)); table.Columns.Add("Total", typeof(decimal));
            foreach (OrderDraftLine l in draft.Lines) table.Rows.Add(l.Name, l.Size ?? "-", l.Qty, l.UnitPrice, l.LineTotal);
            dgvItems.DataSource = table;

            DataTable promos = service.GetOrderPromos(draft.BranchId);
            AddNoneRow(promos, "PromotionId", "Name", "No promo");
            cboPromo.DisplayMember = "Name"; cboPromo.ValueMember = "PromotionId"; cboPromo.DataSource = promos;
            cboPromo.SelectedValue = draft.PromotionId ?? 0;

            // Rewards the customer can afford (members only).
            DataTable rewards = service.GetAffordableRewards(draft.CustomerId is null ? -1 : draft.CustomerPoints);
            AddNoneRow(rewards, "RewardId", "Name", draft.CustomerId is null ? "Walk-in guest: no points" : "Don't redeem points");
            cboReward.DisplayMember = "Name"; cboReward.ValueMember = "RewardId"; cboReward.DataSource = rewards;
            flowReward.Enabled = draft.CustomerId is not null && rewards.Rows.Count > 1;

            Recalculate();
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not open the payment.", ex); return false; }
    }

    private void DgvItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (string money in new[] { "Price", "Total" })
            if (dgvItems.Columns.Contains(money))
            {
                dgvItems.Columns[money]!.DefaultCellStyle.Format = "N2";
                dgvItems.Columns[money]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        if (dgvItems.Columns.Contains("Qty")) dgvItems.Columns["Qty"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        if (dgvItems.Columns.Contains("Item")) dgvItems.Columns["Item"]!.FillWeight = 200;
    }

    private static void AddNoneRow(DataTable table, string idColumn, string nameColumn, string text)
    {
        // The other columns (DiscountType, PointsRequired, ...) come from NOT NULL database columns; the "none" row leaves them empty.
        foreach (DataColumn column in table.Columns) column.AllowDBNull = true;
        DataRow none = table.NewRow(); none[idColumn] = 0; none[nameColumn] = text;
        table.Rows.InsertAt(none, 0);
    }

    private static DataRowView? Chosen(ComboBox combo) =>
        combo.SelectedItem is DataRowView r && Convert.ToInt32(r[0]) != 0 ? r : null;

    private decimal PromoDiscount() =>
        Chosen(cboPromo) is { } p ? OrderRules.PromoDiscount((string)p["DiscountType"], Convert.ToDecimal(p["DiscountValue"]), draft.Subtotal) : 0m;

    private decimal RewardDiscount() => Chosen(cboReward) is { } r ? Convert.ToDecimal(r["DiscountValue"]) : 0m;

    private decimal Discount() => Math.Min(draft.Subtotal, PromoDiscount() + RewardDiscount());

    private decimal AmountDue() => draft.Subtotal - Discount();

    private void Totals_Changed(object sender, EventArgs e) => Recalculate();

    private void NumTendered_KeyUp(object sender, KeyEventArgs e) => Recalculate();

    private void Recalculate()
    {
        decimal due = AmountDue();
        lblTotals.Text = $"Subtotal:  PHP {draft.Subtotal:N2}     Discount:  PHP {Discount():N2}";
        lblDue.Text = $"Total:  PHP {due:N2}";
        decimal tendered = numTendered.Value;
        txtChange.Text = tendered >= due ? (tendered - due).ToString("N2") : $"short by {due - tendered:N2}";
    }

    private void CboMethod_SelectedIndexChanged(object sender, EventArgs e) => ShowMethodFields();

    private void ShowMethodFields()
    {
        string method = cboMethod.Text;
        flowTendered.Visible = flowChange.Visible = method == "Cash";
        flowCardType.Visible = flowLast4.Visible = flowApproval.Visible = method == "Card";
        flowProvider.Visible = flowWalletRef.Visible = method == "E-Wallet";
    }

    private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e) => DialogHelper.DigitsOnly(e);

    private bool ValidateInputs()
    {
        decimal due = AmountDue();
        switch (cboMethod.Text)
        {
            case "Cash":
                if (numTendered.Value < due) return DialogHelper.Invalid($"Amount tendered must be at least PHP {due:N2}.", numTendered);
                break;
            case "Card":
                if (cboCardType.SelectedItem is null) return DialogHelper.Invalid("Select the card type.", cboCardType);
                if (txtCardLast4.Text.Length != 4 || !txtCardLast4.Text.All(char.IsDigit)) return DialogHelper.Invalid("Enter the last 4 digits of the card.", txtCardLast4);
                if (txtApproval.Text.Trim().Length < 4) return DialogHelper.Invalid("Enter the approval reference number from the card terminal.", txtApproval);
                break;
            case "E-Wallet":
                if (cboProvider.SelectedItem is null) return DialogHelper.Invalid("Select GCash or Maya.", cboProvider);
                string reference = txtWalletRef.Text.Trim();
                if (reference.Length < 6 || !reference.All(char.IsLetterOrDigit))
                    return DialogHelper.Invalid("Enter the e-wallet reference number (letters and digits, at least 6).", txtWalletRef);
                break;
            default:
                return DialogHelper.Invalid("Select a payment method.", cboMethod);
        }
        return true;
    }

    private void BtnPay_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;   // dialog stays open, nothing saved
        try
        {
            var payment = new PaymentRequest
            {
                Method = cboMethod.Text,
                AmountTendered = numTendered.Value,
                CardType = cboCardType.Text,
                CardLast4 = txtCardLast4.Text,
                ApprovalReference = txtApproval.Text.Trim(),
                Provider = cboProvider.Text,
                WalletReference = txtWalletRef.Text.Trim(),
                PromotionId = Chosen(cboPromo) is { } p ? Convert.ToInt32(p["PromotionId"]) : null,
                RewardId = draft.CustomerId is not null && Chosen(cboReward) is { } r ? Convert.ToInt32(r["RewardId"]) : null,
            };
            (OrderId, ChangeGiven) = service.PlaceAndPay(draft, payment);
            DialogResult = DialogResult.OK;
        }
        catch (InvalidOperationException ex)
        {
            // A business rule failed (stock, promo, points): nothing was saved; the dialog stays open.
            MessageBox.Show(ex.Message + "\n\nNothing was saved.", "Payment Not Completed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"The payment couldn't be completed, so nothing was saved and nothing was charged. Please try again.\n\nDetails: {ex.Message}",
                "Payment Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
