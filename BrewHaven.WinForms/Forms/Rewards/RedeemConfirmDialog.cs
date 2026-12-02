namespace BrewHaven.WinForms.Forms.Rewards;

/// <summary>
/// Confirmation pop-up for redeeming a reward or points promo: shows the points to deduct and the remaining balance.
/// "Redeem" re-checks everything in a transaction, deducts the points, saves the redemption and exposes the generated
/// <see cref="RedemptionCode"/>.
/// </summary>
public partial class RedeemConfirmDialog : Form
{
    private readonly RewardService service = new();
    private readonly int customerId;
    private readonly string kind;   // "Reward" or "Promo"
    private readonly int itemId;
    private readonly int points;

    public string RedemptionCode { get; private set; } = "";
    public int RemainingPoints { get; private set; }

    public RedeemConfirmDialog() : this(0, "", 0, "Reward", 0, "", "", 0) { }

    public RedeemConfirmDialog(int customerId, string customerName, int balance, string kind, int itemId, string itemName, string benefit, int points)
    {
        InitializeComponent();
        this.customerId = customerId; this.kind = kind; this.itemId = itemId; this.points = points;
        int remaining = balance - points;
        lblSummary.Text =
            $"Customer:  {customerName}\n" +
            $"{kind}:  {itemName}  ({benefit})\n\n" +
            $"Current balance:  {balance:N0} points\n" +
            $"Points to deduct:  {points:N0} points\n" +
            $"Remaining balance:  {remaining:N0} points";
        lblNotEnough.Visible = remaining < 0;
        lblNotEnough.Text = remaining < 0 ? $"Not enough points: {customerName} needs {-remaining:N0} more." : "";
        btnSave.Enabled = remaining >= 0;
    }

    private void RedeemConfirmDialog_Load(object sender, EventArgs e) => FontHelper.ApplyToAll(this);

    private void BtnSave_Click(object sender, EventArgs e)
    {
        try
        {
            (RedemptionCode, RemainingPoints) = service.Redeem(customerId, kind, itemId, points);
            DialogResult = DialogResult.OK;
        }
        catch (InvalidOperationException ex) { MessageBox.Show(ex.Message, "Cannot Redeem", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not complete the redemption.", ex); }
    }
}
