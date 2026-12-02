using System.Data;

namespace BrewHaven.WinForms.Forms.ManageUsers;

/// <summary>
/// Pop-up used for both Create (empty, "Save") and Edit (pre-filled, "Update") of a user account.
/// Returns DialogResult.OK only after the database save succeeds.
/// </summary>
public partial class UserDialog : Form
{
    private const int MinPasswordLength = 6;

    /// <summary>True for the Admin role: they may only see, create, edit and remove Manager and Staff accounts.</summary>
    public static bool AdminRestricted => UserService.AdminRestricted;

    private readonly UserService service = new();
    private readonly int? userId;
    private readonly bool editingSelf;
    private int? loadedRoleId, loadedBranchId;

    public UserDialog() : this(null) { }

    public UserDialog(int? userId)
    {
        InitializeComponent();
        this.userId = userId;
        bool editing = userId.HasValue;
        editingSelf = editing && userId == Session.CurrentUser?.UserId;
        Text = editing ? "Edit User" : "Add User";
        lblTitle.Text = editing ? "Edit user account" : "New user account";
        btnSave.Text = editing ? "Update" : "Save";
        lblPassword.Text = editing ? "NEW PASSWORD" : "PASSWORD *";
        lblPasswordHint.Text = editing
            ? "Leave the password blank to keep the current password."
            : $"Password must be at least {MinPasswordLength} characters.";
        cboStatus.SelectedIndex = 0;
    }

    private void UserDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        bool ok = (!userId.HasValue || LoadRecord(userId.Value)) && LoadLookups();
        if (!ok) { DialogHelper.CancelAfterLoad(this); return; }
        txtFullName.Focus();
    }

    private bool LoadRecord(int id)
    {
        try
        {
            var found = service.Get(id);
            if (found is null)
            {
                MessageBox.Show("This user no longer exists. It may have been archived.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            AppUser user = found.Value.User;
            txtFullName.Text = user.FullName;
            txtUsername.Text = user.Username;
            txtEmail.Text = user.Email;
            txtContact.Text = user.ContactNumber ?? "";
            loadedRoleId = user.RoleId;
            loadedBranchId = user.BranchId;
            cboStatus.SelectedItem = user.IsActive ? "Active" : "Inactive";
            return true;
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the user.", ex); return false; }
    }

    private bool LoadLookups()
    {
        try
        {
            DataTable roles = service.GetRoleOptions();   // Admin can only assign Manager or Staff
            cboRole.DisplayMember = "RoleName"; cboRole.ValueMember = "RoleId"; cboRole.DataSource = roles;

            DataTable branches = service.GetBranchOptions(loadedBranchId);
            DataRow none = branches.NewRow(); none["BranchId"] = 0; none["BranchName"] = "(No branch)";
            branches.Rows.InsertAt(none, 0);
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = branches;

            if (loadedRoleId.HasValue) cboRole.SelectedValue = loadedRoleId.Value;
            else if (roles.Rows.Count > 0) cboRole.SelectedIndex = roles.Rows.Count - 1;   // lowest-privilege role (Staff) for new users
            cboBranch.SelectedValue = loadedBranchId ?? 0;
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load roles and branches.", ex); return false; }
    }

    private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e) => DialogHelper.DigitsOnly(e);

    private bool ValidateInputs()
    {
        string fullName = txtFullName.Text.Trim(), username = txtUsername.Text.Trim(), email = txtEmail.Text.Trim();
        string contact = txtContact.Text.Trim(), password = txtPassword.Text;

        if (fullName.Length == 0) return DialogHelper.Invalid("Full name is required.", txtFullName);
        if (username.Length == 0) return DialogHelper.Invalid("Username is required.", txtUsername);
        if (!Validation.IsValidUsername(username))
            return DialogHelper.Invalid("Username must be 3-50 characters: letters, numbers, dot, dash or underscore (no spaces).", txtUsername);
        if (email.Length == 0) return DialogHelper.Invalid("Email is required.", txtEmail);
        if (!Validation.IsValidEmail(email)) return DialogHelper.Invalid("Enter a valid email address, e.g. name@example.com.", txtEmail);
        if (contact.Length == 0) return DialogHelper.Invalid("Contact number is required.", txtContact);
        if (!Validation.IsValidPhMobile(contact)) return DialogHelper.Invalid("Contact number must be an 11-digit PH mobile number starting with 09 (e.g. 09171234567).", txtContact);
        if (cboRole.SelectedValue is null) return DialogHelper.Invalid("Select a role.", cboRole);
        if (cboStatus.SelectedItem is null) return DialogHelper.Invalid("Select a status.", cboStatus);
        if (!userId.HasValue && password.Length == 0) return DialogHelper.Invalid("Password is required for a new user.", txtPassword);
        if (password.Length > 0 && password.Length < MinPasswordLength)
            return DialogHelper.Invalid($"Password must be at least {MinPasswordLength} characters.", txtPassword);
        if (editingSelf && cboStatus.Text != "Active") return DialogHelper.Invalid("You can't deactivate the account you are signed in with.", cboStatus);
        if (editingSelf && cboRole.Text != Session.CurrentUser?.RoleName)
            return DialogHelper.Invalid("You can't change the role of the account you are signed in with.", cboRole);
        try
        {
            var (usernameTaken, emailTaken) = service.CheckDuplicates(username, email, userId ?? 0);
            if (usernameTaken) return DialogHelper.Invalid($"The username \"{username}\" is already taken.", txtUsername);
            if (emailTaken) return DialogHelper.Invalid($"The email \"{email}\" is already used by another account.", txtEmail);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not check for duplicates.", ex); return false; }
        return true;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;   // dialog stays open
        try
        {
            int branchId = Convert.ToInt32(cboBranch.SelectedValue ?? 0);
            var user = new AppUser
            {
                UserId = userId ?? 0,
                FullName = txtFullName.Text.Trim(),
                Username = txtUsername.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                ContactNumber = txtContact.Text.Trim(),
                RoleId = Convert.ToInt32(cboRole.SelectedValue),
                BranchId = branchId == 0 ? null : branchId,
                IsActive = cboStatus.Text == "Active",
            };
            if (!service.Save(user, txtPassword.Text.Length > 0 ? txtPassword.Text : null))
            {
                MessageBox.Show("Nothing was saved: the user no longer exists.", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (editingSelf && Session.CurrentUser is { } me)
            { me.FullName = user.FullName; me.Username = user.Username; me.BranchId = user.BranchId; }
            DialogResult = DialogResult.OK;   // closes the dialog; the list page reloads
        }
        catch (DuplicateRecordException)
        {
            MessageBox.Show("That username or email is already used by another account.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the user.", ex); }
    }
}
