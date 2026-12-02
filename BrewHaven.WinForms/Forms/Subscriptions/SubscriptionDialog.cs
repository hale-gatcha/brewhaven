namespace BrewHaven.WinForms.Forms.Subscriptions;

/// <summary>
/// Pop-up used for both Create (empty, "Save") and Edit (pre-filled, "Update") of a subscription plan.
/// Returns DialogResult.OK only after the database save succeeds.
/// </summary>
public partial class SubscriptionDialog : Form
{
    private readonly SubscriptionService service = new();
    private readonly int? subscriptionId;

    public SubscriptionDialog() : this(null) { }

    public SubscriptionDialog(int? subscriptionId)
    {
        InitializeComponent();
        this.subscriptionId = subscriptionId;
        bool editing = subscriptionId.HasValue;
        Text = editing ? "Edit Subscription" : "Create Subscription";
        lblTitle.Text = editing ? "Edit subscription plan" : "New subscription plan";
        btnSave.Text = editing ? "Update" : "Save";
        cboStatus.SelectedIndex = 0;
        dtpStart.Value = DateTime.Today; dtpEnd.Value = DateTime.Today.AddYears(1);
    }

    private void SubscriptionDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        if (subscriptionId.HasValue && !LoadRecord(subscriptionId.Value)) DialogHelper.CancelAfterLoad(this);
        txtName.Focus();
    }

    private bool LoadRecord(int id)
    {
        try
        {
            Subscription? s = service.Get(id);
            if (s is null)
            {
                MessageBox.Show("This subscription no longer exists. It may have been archived.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            txtName.Text = s.Name;
            txtTerms.Text = s.TermsAndConditions.ReplaceLineEndings("\r\n");
            numPrice.Value = Math.Clamp(s.MonthlyPrice, numPrice.Minimum, numPrice.Maximum);
            dtpStart.Value = s.StartsAt;
            dtpEnd.Value = s.EndsAt;
            cboStatus.SelectedItem = s.IsActive ? "Active" : "Inactive";
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the subscription.", ex); return false; }
    }

    private bool ValidateInputs()
    {
        string name = txtName.Text.Trim();
        if (name.Length == 0) return DialogHelper.Invalid("Plan name is required.", txtName);
        if (txtTerms.Text.Trim().Length == 0) return DialogHelper.Invalid("Terms & Conditions are required.", txtTerms);
        if (cboStatus.SelectedItem is null) return DialogHelper.Invalid("Select a status.", cboStatus);
        if (dtpEnd.Value.Date < dtpStart.Value.Date) return DialogHelper.Invalid("The end date must be on or after the start date.", dtpEnd);
        try
        {
            if (service.NameExists(name, subscriptionId ?? 0)) return DialogHelper.Invalid($"A plan named \"{name}\" already exists.", txtName);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not check for duplicates.", ex); return false; }
        return true;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;   // dialog stays open
        try
        {
            var plan = new Subscription
            {
                SubscriptionId = subscriptionId ?? 0,
                Name = txtName.Text.Trim(),
                TermsAndConditions = txtTerms.Text.Trim(),
                MonthlyPrice = numPrice.Value,
                StartsAt = dtpStart.Value.Date,
                EndsAt = dtpEnd.Value.Date,
                IsActive = cboStatus.Text == "Active",
            };
            if (!service.Save(plan))
            {
                MessageBox.Show("Nothing was saved: the subscription no longer exists.", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;   // closes the dialog; the list page reloads
        }
        catch (DuplicateRecordException) { MessageBox.Show("A plan with that name already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the subscription.", ex); }
    }
}
