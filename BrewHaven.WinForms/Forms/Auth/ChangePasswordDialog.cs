namespace BrewHaven.WinForms.Forms.Auth;

/// <summary>
/// "Change Password" from the role dropdown in the top bar: the signed-in user enters their current password and a new one
/// (twice). Returns DialogResult.OK only after the database save succeeds.
/// </summary>
public partial class ChangePasswordDialog : Form
{
    private const int MinPasswordLength = 6;   // same rule as Manage Users
    private readonly UserService userService = new();

    public ChangePasswordDialog()
    {
        InitializeComponent();
        lblHint.Text = $"Password must be at least {MinPasswordLength} characters.";
    }

    private void ChangePasswordDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        txtCurrent.Focus();
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (!IsValid()) return;
        UserAccount? user = Session.CurrentUser;
        if (user is null) { DialogResult = DialogResult.Cancel; return; }
        try
        {
            Cursor = Cursors.WaitCursor;
            if (!userService.ChangeOwnPassword(user, txtCurrent.Text, txtNew.Text))
            {
                DialogHelper.Invalid("The current password is incorrect.", txtCurrent);
                txtCurrent.SelectAll();
                return;
            }
            MessageBox.Show("Your password has been changed.", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not change the password.", ex); }
        finally { Cursor = Cursors.Default; }
    }

    private bool IsValid()
    {
        if (txtCurrent.Text.Length == 0) return DialogHelper.Invalid("Enter your current password.", txtCurrent);
        if (txtNew.Text.Length < MinPasswordLength) return DialogHelper.Invalid($"The new password must be at least {MinPasswordLength} characters.", txtNew);
        if (txtNew.Text == txtCurrent.Text) return DialogHelper.Invalid("The new password must be different from the current one.", txtNew);
        if (txtConfirm.Text != txtNew.Text) return DialogHelper.Invalid("The new passwords do not match.", txtConfirm);
        return true;
    }
}
