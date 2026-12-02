namespace BrewHaven.WinForms.Forms.Feedback;

/// <summary>
/// Admin pop-up: manage one concern. Only the management fields can change (Status, Resolution / Response notes,
/// and a new internal note); Type, Category, Customer, Subject, Message and Rating are read-only.
/// A Complaint can't be Resolved / Closed without resolution notes. DialogResult = OK only after the save succeeds.
/// </summary>
public partial class ManageConcernDialog : Form
{
    private readonly int feedbackId;
    private readonly FeedbackService service = new();
    private ConcernDetails? record;

    public ManageConcernDialog() : this(0) { }

    public ManageConcernDialog(int feedbackId)
    {
        InitializeComponent();
        this.feedbackId = feedbackId;
        ClientSize = new System.Drawing.Size(ClientSize.Width, Math.Min(ClientSize.Height, Screen.PrimaryScreen?.WorkingArea.Height - 60 ?? ClientSize.Height));
    }

    private void ManageConcernDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        try
        {
            record = service.GetDetails(feedbackId);
            if (record is null || record.IsArchived)
            {
                MessageBox.Show("This entry no longer exists or was archived.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogHelper.CancelAfterLoad(this);
                return;
            }
            Text = $"Manage Concern - #{record.FeedbackId}";
            lblTitle.Text = $"Manage concern #{record.FeedbackId}";
            PillLabel.SetConcernBadges(lblTypeBadge, lblStatusBadge, record.Type, record.Status);
            txtCategory.Text = record.Category;
            txtCustomer.Text = record.CustomerName;
            txtBranch.Text = record.BranchName;
            txtSubject.Text = record.Subject;
            flowRating.Visible = record.Type == "Feedback";
            ratingStars.Rating = record.Rating;
            txtMessage.Text = record.Message.ReplaceLineEndings("\r\n");
            txtInternalNotes.Text = (record.InternalNotes ?? "No internal notes yet.").ReplaceLineEndings("\r\n");
            cboStatus.SelectedItem = record.Status;
            txtResolution.Text = (record.ResolutionNotes ?? "").ReplaceLineEndings("\r\n");
            cboStatus.Focus();
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the concern.", ex); DialogHelper.CancelAfterLoad(this); }
    }

    private bool ValidateInputs()
    {
        if (cboStatus.SelectedItem is null) return DialogHelper.Invalid("Select a status.", cboStatus);
        if (record!.Type == "Complaint" && cboStatus.Text is "Resolved" or "Closed" && txtResolution.Text.Trim().Length == 0)
            return DialogHelper.Invalid("Add resolution notes before setting a complaint to Resolved or Closed.", txtResolution);
        if (cboStatus.Text is "Resolved" or "Closed" && txtResolution.Text.Trim().Length == 0 &&
            MessageBox.Show("There are no resolution / response notes. Save anyway?", "No Notes",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        { txtResolution.Focus(); return false; }
        return true;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (record is null || !ValidateInputs()) return;   // dialog stays open
        try
        {
            service.Manage(feedbackId, cboStatus.Text, txtResolution.Text, txtNewNote.Text);
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex) { MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the changes.", ex); }
    }
}
