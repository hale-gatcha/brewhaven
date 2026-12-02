namespace BrewHaven.WinForms.Forms.Archive;

/// <summary>
/// Small pop-up shown after the "Archive this record?" confirmation: an optional Reason (up to 250 characters) and
/// Archive / Cancel. The caller reads <see cref="Reason"/> (null when left blank) and does the archive itself.
/// </summary>
public partial class ArchiveReasonDialog : Form
{
    /// <summary>The trimmed reason, or null when left blank.</summary>
    public string? Reason { get; private set; }

    public ArchiveReasonDialog() : this("") { }

    /// <param name="recordLabel">What is being archived, e.g. "Customer: Juan Dela Cruz".</param>
    public ArchiveReasonDialog(string recordLabel)
    {
        InitializeComponent();
        txtReason.MaxLength = ArchiveRules.ReasonMaxLength;
        lblRecord.Text = recordLabel;
        UpdateCounter();
    }

    private void ArchiveReasonDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        txtReason.Focus();
    }

    private void TxtReason_TextChanged(object sender, EventArgs e) => UpdateCounter();

    private void UpdateCounter() => lblCounter.Text = $"{txtReason.TextLength} / {ArchiveRules.ReasonMaxLength}";

    private void BtnArchive_Click(object sender, EventArgs e)
    {
        try
        {
            Reason = ArchiveRules.NormalizeReason(txtReason.Text);
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex) { DialogHelper.Invalid(ex.Message, txtReason); }
    }
}
