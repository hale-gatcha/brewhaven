using System.Diagnostics;

namespace BrewHaven.WinForms.Forms.Retention;

/// <summary>
/// "Take Action" pop-up for an at-risk customer. Customer and Trigger are filled in from the BI data (read-only);
/// the Manager picks the Action Type (Promo only for Send Promo, Bonus Points only for Give Bonus Points) and must write a
/// Reason of at least 15 characters. Validation keeps the dialog open; a second action within 7 days asks for confirmation.
/// DialogResult.OK only after the transaction (action + points + promo offer + ActivityLog) has been saved.
/// </summary>
public partial class ActionDialog : Form
{
    private readonly RetentionService service = new();
    private readonly AtRiskCustomer? customer;
    private readonly DateTime actionDate = DateTime.Now;
    private bool saving;

    public ActionDialog() : this(null) { }

    public ActionDialog(AtRiskCustomer? customer)
    {
        InitializeComponent();
        this.customer = customer;
        cboActionType.Items.AddRange(RetentionRules.ActionTypes);
        cboActionType.SelectedIndex = -1;
        numPoints.Minimum = RetentionRules.MinBonusPoints;
        numPoints.Maximum = RetentionRules.MaxBonusPoints;
        numPoints.Value = 50;
        if (customer is not null)
        {
            txtCustomer.Text = $"{customer.FullName}  ·  {(customer.CustomerCode.Length > 0 ? customer.CustomerCode : "no code")}  ·  {customer.Contact ?? "no contact"}";
            txtTrigger.Text = $"{customer.TriggerType}: {customer.TriggerDetail}";
            txtHistory.Text = $"{customer.TotalOrders} paid order{(customer.TotalOrders == 1 ? "" : "s")}, PHP {customer.TotalSpent:N2} spent, " +
                              $"{customer.LoyaltyPoints} points  ·  Last action: " +
                              (customer.LastActionDate is DateTime d ? $"{d:MMM d, yyyy} ({customer.LastActionType})" : "None");
        }
        txtDate.Text = actionDate.ToString("MMMM d, yyyy  h:mm tt");
        txtCreatedBy.Text = $"{Session.CurrentUser?.FullName} ({Session.CurrentUser?.RoleName})";
        ShowExtraFields();
        UpdateReasonCount();
    }

    private async void ActionDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        cboActionType.Focus();
        try
        {
            List<PromoOption> promos = await Task.Run(service.GetActivePromos);
            if (IsDisposed) return;
            cboPromo.Items.Clear();
            cboPromo.Items.AddRange(promos.Cast<object>().ToArray());
            cboPromo.Enabled = promos.Count > 0;
            lblPromoHint.Text = promos.Count > 0 ? $"{promos.Count} active promo{(promos.Count == 1 ? "" : "s")} for your branch."
                                                 : "There are no active promos for your branch. Create one in Manage Promotions first.";
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            if (IsDisposed) return;
            cboPromo.Enabled = false;
            lblPromoHint.Text = "Unable to load promos.";
        }
    }

    private void CboActionType_SelectedIndexChanged(object? sender, EventArgs e) => ShowExtraFields();

    /// <summary>Promo is shown only for Send Promo, Bonus Points only for Give Bonus Points (their rows collapse otherwise).</summary>
    private void ShowExtraFields()
    {
        bool promo = cboActionType.Text == RetentionRules.SendPromo, points = cboActionType.Text == RetentionRules.GiveBonusPoints;
        lblPromo.Visible = pnlPromo.Visible = lblPromoHint.Visible = promo;
        lblPoints.Visible = pnlPoints.Visible = lblPointsHint.Visible = points;
    }

    private void TxtReason_TextChanged(object? sender, EventArgs e) => UpdateReasonCount();

    private void UpdateReasonCount()
    {
        int length = txtReason.Text.Trim().Length;
        lblReasonCount.Text = length >= RetentionRules.MinReasonLength
            ? $"{length} characters  ·  OK"
            : $"{length} / {RetentionRules.MinReasonLength} characters minimum: explain why this action fits the customer's data";
        lblReasonCount.ForeColor = length >= RetentionRules.MinReasonLength ? Ui.TrendUp : Ui.Muted;
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        if (saving || customer is null) return;
        var action = new NewCustomerAction
        {
            CustomerId = customer.CustomerId,
            CustomerName = customer.FullName,
            TriggerType = customer.TriggerType,
            TriggerDetail = customer.TriggerDetail,
            DaysInactive = customer.DaysInactive,
            LastOrderDate = customer.LastOrderDate,
            ActionType = cboActionType.Text,
            PromoId = (cboPromo.SelectedItem as PromoOption)?.PromotionId,
            BonusPoints = cboActionType.Text == RetentionRules.GiveBonusPoints ? (int)numPoints.Value : null,
            Reason = txtReason.Text,
        };
        if (!IsValid(action)) return;

        SetSaving(true);
        try
        {
            // A second action for the same customer within 7 days needs the Manager's confirmation.
            DateTime? recent = await Task.Run(() => service.GetRecentActionDate(customer.CustomerId));
            if (recent is DateTime last && MessageBox.Show(
                    $"An action was already taken for {customer.FullName} on {last:MMM d, yyyy h:mm tt}.\n\nTake another action anyway?",
                    "Recent Action", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            await Task.Run(() => service.Save(action));
            string extra = action.BonusPoints is int p ? $"\n{p} bonus points were added to the customer's balance." :
                           action.PromoId is not null ? "\nThe promo was recorded as offered to this customer." : "";
            MessageBox.Show($"The retention action for {customer.FullName} was saved.{extra}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (InvalidOperationException ex) { MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the action. Nothing was changed.", ex); }
        finally { if (!IsDisposed) SetSaving(false); }
    }

    private bool IsValid(NewCustomerAction a)
    {
        if (!RetentionRules.ActionTypes.Contains(a.ActionType)) return DialogHelper.Invalid("Choose an Action Type.", cboActionType);
        if (a.ActionType == RetentionRules.SendPromo && a.PromoId is null)
            return DialogHelper.Invalid(cboPromo.Enabled ? "Choose the promo to send." : "There is no active promo to send. Pick another Action Type.", cboPromo.Enabled ? cboPromo : cboActionType);
        if (RetentionRules.Validate(a) is string problem)
            return DialogHelper.Invalid(problem, problem.StartsWith("Bonus") ? numPoints : txtReason);
        return true;
    }

    private void SetSaving(bool value)
    {
        saving = value;
        btnSave.Enabled = btnCancel.Enabled = !value;
        btnSave.Text = value ? "Saving..." : "Save";
        Cursor = value ? Cursors.WaitCursor : Cursors.Default;
    }
}
