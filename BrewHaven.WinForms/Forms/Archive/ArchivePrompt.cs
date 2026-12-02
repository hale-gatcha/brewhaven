namespace BrewHaven.WinForms.Forms.Archive;

/// <summary>
/// The one archive flow every page uses: Yes/No confirmation ("Archive this record? You can restore it later from the
/// Archive page."), then the <see cref="ArchiveReasonDialog"/> pop-up, then (after the page archives) a success message.
/// </summary>
public static class ArchivePrompt
{
    /// <summary>
    /// Asks for confirmation and an optional reason. <paramref name="warning"/> (e.g. a branch that still has active users) is
    /// shown above the confirmation text. Returns false when the user cancels at either step.
    /// </summary>
    public static bool Ask(Control page, string recordLabel, out string? reason, string? warning = null)
    {
        reason = null;
        string text = warning is null
            ? $"{ArchiveRules.ConfirmText}\n\n{recordLabel}"
            : $"{warning}\n\n{ArchiveRules.ConfirmText}\n\n{recordLabel}";
        if (MessageBox.Show(text, "Confirm Archive", MessageBoxButtons.YesNo,
                warning is null ? MessageBoxIcon.Question : MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return false;
        using var dialog = new ArchiveReasonDialog(recordLabel);
        if (dialog.ShowDialog(Ui.DialogOwner(page)) != DialogResult.OK) return false;
        reason = dialog.Reason;
        return true;
    }

    /// <summary>Success message after archiving. Staff (no Archive page) is told a Manager can restore it.</summary>
    public static void Done(string recordLabel)
    {
        string role = Session.CurrentUser?.RoleName ?? "";
        string restore = ArchiveRules.HasArchivePage(role)
            ? "You can restore it later from the Archive page."
            : "A Manager can restore it from the Archive page.";
        ArchiveNotifier.Raise();
        MessageBox.Show($"{recordLabel} was archived.\n{restore}", "Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Message when nothing was archived because someone else already archived (or changed) the record.</summary>
    public static void NotArchived(string recordLabel) =>
        MessageBox.Show($"{recordLabel} could not be archived. It may already be archived, or you may not be allowed to archive it.",
            "Not Archived", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
