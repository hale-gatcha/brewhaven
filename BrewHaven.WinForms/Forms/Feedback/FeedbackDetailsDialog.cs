namespace BrewHaven.WinForms.Forms.Feedback;

/// <summary>
/// Read-only "Concern Details" pop-up: every field of one feedback / inquiry / complaint, with Type and Status badges
/// and a star rating. Loaded through FeedbackRepository, so each role only sees what it may see
/// (Staff: what they logged; Manager: their branch; Admin: everything).
/// "Manage" (Admin only) closes it with DialogResult.Yes so the list page can open ManageConcernDialog.
/// Internal notes are shown to Admin and Manager, never to Staff.
/// </summary>
public partial class FeedbackDetailsDialog : Form
{
    private readonly int feedbackId;

    public FeedbackDetailsDialog() : this(0, false) { }

    /// <param name="canManage">Shows the Manage button (Admin only; the repository enforces it anyway).</param>
    public FeedbackDetailsDialog(int feedbackId, bool canManage)
    {
        InitializeComponent();
        this.feedbackId = feedbackId;
        btnManage.Visible = canManage && FeedbackService.CurrentRoleIs("Admin");
        btnManage.DialogResult = DialogResult.Yes;   // Manage: close and let the list page open ManageConcernDialog
        flowInternalNotes.Visible = !FeedbackService.CurrentRoleIs("Staff");
        // Fit smaller screens: the field area scrolls if the window would be taller than the screen.
        ClientSize = new System.Drawing.Size(ClientSize.Width, Math.Min(ClientSize.Height, Screen.PrimaryScreen?.WorkingArea.Height - 60 ?? ClientSize.Height));
    }

    private void FeedbackDetailsDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        if (!LoadRecord()) DialogHelper.CancelAfterLoad(this);
    }

    /// <summary>Start on the Close button with nothing highlighted in the read-only boxes.</summary>
    private void FeedbackDetailsDialog_Shown(object sender, EventArgs e)
    {
        foreach (var box in new[] { txtMessage, txtResolution, txtInternalNotes }) { box.SelectionStart = 0; box.SelectionLength = 0; }
        btnClose.Focus();
    }

    private static string Stamp(DateTime? value) => value is DateTime d ? d.ToString("MMM d, yyyy h:mm tt") : "-";

    private bool LoadRecord()
    {
        try
        {
            ConcernDetails? r = new FeedbackService().GetDetails(feedbackId);
            if (r is null)
            {
                MessageBox.Show("This entry no longer exists, was archived, or isn't available to your account.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            txtFeedbackNo.Text = r.IsArchived ? $"#{r.FeedbackId}  (archived)" : $"#{r.FeedbackId}";
            txtDateSubmitted.Text = $"{Stamp(r.DateSubmitted)}  ·  {r.SubmittedVia}";
            PillLabel.SetConcernBadges(lblTypeBadge, lblStatusBadge, r.Type, r.Status);
            txtCategory.Text = r.Category;
            flowRating.Visible = r.Type == "Feedback";   // rating only applies to Feedback
            ratingStars.Rating = r.Rating;
            txtCustomer.Text = r.CustomerName;
            txtContact.Text = r.CustomerContact ?? "-";
            txtEmail.Text = r.CustomerEmail ?? "-";
            txtBranch.Text = r.BranchName;
            txtLoggedBy.Text = r.LoggedBy;
            txtSubject.Text = r.Subject;
            // Windows TextBoxes need \r\n for line breaks.
            txtMessage.Text = r.Message.ReplaceLineEndings("\r\n");
            txtResolution.Text = (r.ResolutionNotes ?? "No resolution notes yet.").ReplaceLineEndings("\r\n");
            txtDateResolved.Text = Stamp(r.DateResolved);
            txtUpdatedBy.Text = r.UpdatedBy ?? "-";
            txtUpdatedAt.Text = Stamp(r.UpdatedAt);
            txtInternalNotes.Text = (r.InternalNotes ?? "No internal notes.").ReplaceLineEndings("\r\n");
            btnManage.Visible = btnManage.Visible && !r.IsArchived;   // archived entries can't be managed
            Text = $"Concern Details - #{feedbackId}";
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the concern details.", ex); return false; }
    }
}
