using System.Data;

namespace BrewHaven.WinForms.Forms.Feedback;

/// <summary>
/// Staff pop-up: log a walk-in customer's feedback / inquiry / complaint. Branch is the Staff user's own (read-only);
/// Status = Open, DateSubmitted = now, LoggedBy = current user and SubmittedVia = Walk-in are set automatically.
/// Validation keeps the dialog open; DialogResult = OK only after the save succeeds.
/// </summary>
public partial class LogConcernDialog : Form
{
    private const int WalkInId = 0;
    private readonly FeedbackService service = new();

    public LogConcernDialog()
    {
        InitializeComponent();
        cboType.SelectedIndex = 0;
        cboCategory.SelectedIndex = 0;
        lblNote.Text = $"Message needs at least {FeedbackService.MessageMinLength} characters. Rating is required only for Feedback. " +
                       "Status is set to Open; an Admin will follow it up.";
    }

    private void LogConcernDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        try
        {
            string? branch = service.GetMyBranchName();
            if (branch is null)
            {
                MessageBox.Show("Your account isn't assigned to a branch, so concerns can't be logged. Ask an Admin to set your branch.",
                    "No Branch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogHelper.CancelAfterLoad(this);
                return;
            }
            txtBranch.Text = branch;

            DataTable customers = service.GetActiveCustomers();
            DataRow walkIn = customers.NewRow(); walkIn["CustomerId"] = WalkInId; walkIn["Label"] = "Walk-in guest (no customer record)";
            customers.Rows.InsertAt(walkIn, 0);
            cboCustomer.DisplayMember = "Label"; cboCustomer.ValueMember = "CustomerId"; cboCustomer.DataSource = customers;
            cboCustomer.SelectedValue = WalkInId;
            UpdateGuestFields();
            flowRating.Visible = cboType.Text == "Feedback";
            cboCustomer.Focus();
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not open the Log Concern form.", ex); DialogHelper.CancelAfterLoad(this); }
    }

    private bool IsWalkIn => Convert.ToInt32(cboCustomer.SelectedValue ?? WalkInId) == WalkInId;

    private void UpdateGuestFields() => flowGuestName.Visible = flowGuestContact.Visible = IsWalkIn;

    private void CboCustomer_SelectedIndexChanged(object sender, EventArgs e) => UpdateGuestFields();

    private void CboType_SelectedIndexChanged(object sender, EventArgs e) => flowRating.Visible = cboType.Text == "Feedback";

    private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e) => DialogHelper.DigitsOnly(e);

    private bool ValidateInputs()
    {
        if (cboType.SelectedItem is null) return DialogHelper.Invalid("Select a type.", cboType);
        if (cboCategory.SelectedItem is null) return DialogHelper.Invalid("Select a category.", cboCategory);
        if (txtSubject.Text.Trim().Length == 0) return DialogHelper.Invalid("Subject is required.", txtSubject);
        if (txtMessage.Text.Trim().Length < FeedbackService.MessageMinLength)
            return DialogHelper.Invalid($"Message must be at least {FeedbackService.MessageMinLength} characters.", txtMessage);
        if (cboType.Text == "Feedback" && numRating.Value is < 1m or > 5m) return DialogHelper.Invalid("Feedback needs a rating from 1 to 5.", numRating);
        string contact = txtGuestContact.Text.Trim();
        if (IsWalkIn && contact.Length > 0 && !Validation.IsValidPhMobile(contact))
            return DialogHelper.Invalid("Guest contact number must be 11 digits starting with 09 (or leave it blank).", txtGuestContact);
        return true;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;   // dialog stays open
        try
        {
            service.LogConcern(new NewConcern
            {
                CustomerId = IsWalkIn ? null : Convert.ToInt32(cboCustomer.SelectedValue),
                GuestName = IsWalkIn ? txtGuestName.Text : null,
                GuestContact = IsWalkIn ? txtGuestContact.Text : null,
                Type = cboType.Text,
                Category = cboCategory.Text,
                Subject = txtSubject.Text,
                Message = txtMessage.Text,
                Rating = cboType.Text == "Feedback" ? (int)numRating.Value : null,
            });
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex) { MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not log the concern.", ex); }
    }
}
