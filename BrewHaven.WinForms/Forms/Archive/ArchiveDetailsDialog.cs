using System.Diagnostics;
using System.Drawing;

namespace BrewHaven.WinForms.Forms.Archive;

/// <summary>
/// Read-only pop-up with every field of one archived record (the rows differ per type: tenant, subscription, user, branch,
/// customer, feedback, inventory), followed by when, by whom and why it was archived. Restoring is done on the Archive page.
/// </summary>
public partial class ArchiveDetailsDialog : Form
{
    private readonly ArchiveService service = new();
    private readonly string entityType;
    private readonly int entityId;
    private readonly int tenantId;

    public ArchiveDetailsDialog() : this(ArchiveRules.Customer, 0, 0) { }

    public ArchiveDetailsDialog(string entityType, int entityId, int tenantId)
    {
        InitializeComponent();
        this.entityType = entityType; this.entityId = entityId; this.tenantId = tenantId;
        lblTitle.Text = "Loading...";
        lblSubtitle.Text = $"Archived {entityType.ToLowerInvariant()}";
    }

    private async void ArchiveDetailsDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        try
        {
            ArchiveDetails? details = await Task.Run(() => service.GetDetails(entityType, entityId, tenantId));
            if (IsDisposed) return;
            if (details is null)
            {
                MessageBox.Show("This record is no longer archived (it may have been restored) or isn't available to your account.",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogHelper.CancelAfterLoad(this);
                return;
            }
            Show(details);
        }
        catch (UnauthorizedAccessException ex)
        {
            if (IsDisposed) return;
            MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogHelper.CancelAfterLoad(this);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            if (IsDisposed) return;
            DialogHelper.ShowError("Could not load the archived record.", ex);
            DialogHelper.CancelAfterLoad(this);
        }
    }

    private void Show(ArchiveDetails d)
    {
        lblTitle.Text = d.Title;
        lblSubtitle.Text = $"Archived {d.EntityType.ToLowerInvariant()}" + (string.IsNullOrEmpty(d.TenantName) ? "" : $"  ·  {d.TenantName}");

        tlpFields.SuspendLayout();
        foreach (var (label, value) in d.Fields) AddRow(label, value, Ui.Espresso);
        AddRow("ARCHIVED", d.ArchivedAt?.ToString("MMMM d, yyyy  h:mm tt") ?? "-", Ui.Danger);
        AddRow("ARCHIVED BY", d.ArchivedBy ?? "-", Ui.Danger);
        tlpFields.ResumeLayout(true);
        txtReason.Text = string.IsNullOrWhiteSpace(d.ArchiveReason) ? "(no reason given)" : d.ArchiveReason;
        FontHelper.ApplyToAll(tlpFields);
    }

    /// <summary>Adds a label / value row above the Reason row.</summary>
    private void AddRow(string label, string value, Color valueColor)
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
            Text = value, AutoSize = true, Font = Ui.BodyMedium, ForeColor = valueColor, Margin = new Padding(0, 5, 0, 5),
            MaximumSize = new Size(400, 0), UseMnemonic = false,
        }, 1, row);
    }
}
