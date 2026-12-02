using System.Diagnostics;
using System.Drawing;

namespace BrewHaven.WinForms.Forms.Retention;

/// <summary>Read-only pop-up with every field of one retention action, the full Reason and the computed Outcome. No Edit: it's an audit record.</summary>
public partial class ActionDetailsDialog : Form
{
    private readonly RetentionService service = new();
    private readonly int actionId;

    public ActionDetailsDialog() : this(0) { }

    public ActionDetailsDialog(int actionId)
    {
        InitializeComponent();
        this.actionId = actionId;
        lblTitle.Text = "Loading...";
    }

    private async void ActionDetailsDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        try
        {
            CustomerActionDetails? a = await Task.Run(() => service.GetDetails(actionId));
            if (IsDisposed) return;
            if (a is null)
            {
                MessageBox.Show("This action no longer exists or belongs to another branch.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogHelper.CancelAfterLoad(this);
                return;
            }
            Show(a);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            if (IsDisposed) return;
            DialogHelper.ShowError("Could not load the action.", ex);
            DialogHelper.CancelAfterLoad(this);
        }
    }

    private void Show(CustomerActionDetails a)
    {
        lblTitle.Text = $"{a.ActionType} for {a.CustomerName}";
        lblOutcome.Text = a.Outcome.ToUpperInvariant();
        lblOutcome.ForeColor = Color.White;
        lblOutcome.BackColor = a.Outcome switch { RetentionRules.Returned => Ui.TrendUp, RetentionRules.NoResponse => Ui.TrendDown, _ => Ui.TrendFlat };
        lblReturned.Text = a.ReturnedOn is DateTime r
            ? $"First paid order after the action: {r:MMM d, yyyy h:mm tt} ({Math.Max(0, (r - a.ActionDate).Days)} days later)"
            : a.Outcome == RetentionRules.Pending
                ? $"No order yet. {Math.Max(0, RetentionRules.ResponseWindowDays - (DateTime.Now - a.ActionDate).Days)} days left before it counts as No Response."
                : $"No paid order in the {RetentionRules.ResponseWindowDays} days after the action (or since).";

        tlpFields.SuspendLayout();
        AddRow("DATE", a.ActionDate.ToString("MMMM d, yyyy  h:mm tt"));
        AddRow("CUSTOMER", $"{a.CustomerName}  ·  {a.CustomerCode ?? "no code"}  ·  {a.Contact ?? "no contact"}");
        AddRow("BRANCH", a.BranchName);
        AddRow("TRIGGER", $"{a.TriggerType}: {a.TriggerDetail}");
        AddRow("DAYS INACTIVE", $"{a.DaysInactive} days" + (a.LastOrderDate is DateTime l ? $" (last order {l:MMM d, yyyy})" : ""));
        AddRow("ACTION TYPE", a.ActionType);
        if (a.PromoName is not null) AddRow("PROMO", a.PromoName + "  (offered to the customer)");
        if (a.BonusPoints is int p) AddRow("BONUS POINTS", $"{p} points added to the customer's balance");
        AddRow("CREATED BY", a.CreatedBy);
        tlpFields.ResumeLayout(true);
        txtReason.Text = a.Reason;
        FontHelper.ApplyToAll(tlpFields);
    }

    /// <summary>Adds a label / value row above the Reason row.</summary>
    private void AddRow(string label, string value)
    {
        int row = tlpFields.RowCount - 1;
        tlpFields.RowCount++;
        tlpFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpFields.SetRow(lblReason, tlpFields.RowCount - 1);
        tlpFields.SetRow(pnlReason, tlpFields.RowCount - 1);
        tlpFields.Controls.Add(new Label
        {
            Text = label, AutoSize = true, Font = Ui.SmallBold, ForeColor = Ui.Muted, Margin = new Padding(0, 6, 12, 6), UseMnemonic = false,
        }, 0, row);
        tlpFields.Controls.Add(new Label
        {
            Text = value, AutoSize = true, Font = Ui.BodyMedium, ForeColor = Ui.Espresso, Margin = new Padding(0, 5, 0, 5),
            MaximumSize = new Size(400, 0), UseMnemonic = false,
        }, 1, row);
    }
}
