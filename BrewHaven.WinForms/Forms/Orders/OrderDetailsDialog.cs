namespace BrewHaven.WinForms.Forms.Orders;

/// <summary>Read-only pop-up with an order's items, totals and payment details.</summary>
public partial class OrderDetailsDialog : Form
{
    private readonly OrderService service = new();
    private readonly int orderId;

    public OrderDetailsDialog() : this(0) { }

    public OrderDetailsDialog(int orderId)
    {
        InitializeComponent();
        this.orderId = orderId;
        lblTitle.Text = $"Order #{orderId}";
    }

    private void OrderDetailsDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        try
        {
            OrderInfo? o = service.Load(orderId);
            if (o is null)
            {
                MessageBox.Show("This order no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogHelper.CancelAfterLoad(this);
                return;
            }
            string table = o.TableNumber is int t ? $"  ·  Table {t}" : "";
            lblHeader.Text =
                $"{o.OrderDate:MMM d, yyyy h:mm tt}  ·  {o.BranchName}  ·  {o.OrderType}{table}  ·  Status: {o.Status}\n" +
                $"Customer: {o.CustomerName}{(o.CustomerCode is null ? "" : $" ({o.CustomerCode})")}  ·  Staff: {o.StaffName}";
            dgvItems.DataSource = o.Items;

            var lines = new List<string>
            {
                $"Subtotal: PHP {o.Subtotal:N2}     Discount: PHP {o.Discount:N2}{(o.PromotionName is null ? "" : $" ({o.PromotionName})")}     Total: PHP {o.Total:N2}"
            };
            if (o.RedemptionNote is not null) lines.Add($"Points redeemed: {o.RedemptionNote}");
            if (o.Payment is { } p)
            {
                string detail = p.Method switch
                {
                    "Card" => $"{p.CardType} ****{p.CardLast4}, approval {p.ReferenceNumber}",
                    "E-Wallet" => $"{p.Provider}, ref {p.ReferenceNumber}",
                    _ => $"tendered PHP {p.AmountPaid:N2}, change PHP {p.ChangeAmount:N2}"
                };
                lines.Add($"Payment: {p.Method} ({detail}) on {p.PaidAt:MMM d, yyyy h:mm tt}{(p.ReceivedBy is null ? "" : $" by {p.ReceivedBy}")}");
                if (o.PointsEarned > 0) lines.Add($"Points earned: {o.PointsEarned}");
            }
            else lines.Add("Payment: not paid yet");
            lblPayment.Text = string.Join("\n", lines);
        }
        catch (Exception ex)
        {
            DialogHelper.ShowError("Could not load the order.", ex);
            DialogHelper.CancelAfterLoad(this);
        }
    }

    private void DgvItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvItems.Columns.Contains("MenuItemId")) dgvItems.Columns["MenuItemId"]!.Visible = false;
        foreach (string money in new[] { "Unit Price", "Line Total" })
            if (dgvItems.Columns.Contains(money))
            {
                dgvItems.Columns[money]!.DefaultCellStyle.Format = "N2";
                dgvItems.Columns[money]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        if (dgvItems.Columns.Contains("Item")) dgvItems.Columns["Item"]!.FillWeight = 200;
    }
}
