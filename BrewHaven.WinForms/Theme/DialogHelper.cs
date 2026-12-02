namespace BrewHaven.WinForms.Theme;

/// <summary>Shared pop-up dialog rules: validation messages keep the dialog open, errors are shown the same way everywhere.</summary>
public static class DialogHelper
{
    /// <summary>Shows the problem and focuses the field; returns false so callers can "return Invalid(...)". The dialog stays open.</summary>
    public static bool Invalid(string message, Control focus)
    {
        MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        focus.Focus();
        return false;
    }

    public static void ShowError(string what, Exception ex) =>
        MessageBox.Show($"{what}\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

    /// <summary>Closes a dialog as cancelled once it has finished opening (used when loading fails).</summary>
    public static void CancelAfterLoad(Form dialog) => dialog.BeginInvoke(() => { dialog.DialogResult = DialogResult.Cancel; });

    /// <summary>KeyPress handler body that only lets digits through.</summary>
    public static void DigitsOnly(KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
    }
}
