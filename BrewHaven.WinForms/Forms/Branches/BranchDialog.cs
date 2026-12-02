using System.Data;

namespace BrewHaven.WinForms.Forms.Branches;

/// <summary>
/// Pop-up used for both Create (empty, "Save") and Edit (pre-filled, "Update") of a branch.
/// Returns DialogResult.OK only after the database save succeeds.
/// </summary>
public partial class BranchDialog : Form
{
    private readonly BranchService service = new();
    private readonly int? branchId;
    private int? loadedManagerId;

    public BranchDialog() : this(null) { }

    public BranchDialog(int? branchId)
    {
        InitializeComponent();
        this.branchId = branchId;
        bool editing = branchId.HasValue;
        Text = editing ? "Edit Branch" : "Create Branch";
        lblTitle.Text = editing ? "Edit branch" : "New branch";
        btnSave.Text = editing ? "Update" : "Save";
        cboStatus.SelectedIndex = 0;
    }

    private void BranchDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        bool ok = (!branchId.HasValue || LoadRecord(branchId.Value)) && LoadManagers();
        if (!ok) { BeginInvoke(() => { DialogResult = DialogResult.Cancel; }); return; }
        txtBranchName.Focus();
    }

    private bool LoadRecord(int id)
    {
        try
        {
            Branch? b = service.Get(id);
            if (b is null)
            {
                MessageBox.Show("This branch no longer exists. It may have been archived.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            txtBranchName.Text = b.BranchName;
            txtAddress.Text = b.Address ?? "";
            txtContact.Text = b.ContactNumber ?? "";
            loadedManagerId = b.ManagerUserId;
            cboStatus.SelectedItem = b.IsActive ? "Active" : "Inactive";
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load the branch.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private bool LoadManagers()
    {
        try
        {
            DataTable managers = service.GetManagerOptions(loadedManagerId);
            DataRow none = managers.NewRow(); none["UserId"] = 0; none["DisplayName"] = "(No manager assigned)";
            managers.Rows.InsertAt(none, 0);
            cboManager.DisplayMember = "DisplayName"; cboManager.ValueMember = "UserId"; cboManager.DataSource = managers;
            cboManager.SelectedValue = loadedManagerId ?? 0;
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load managers.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
    }

    private bool ValidateInputs()
    {
        string name = txtBranchName.Text.Trim(), contact = txtContact.Text.Trim();
        if (name.Length == 0) return DialogHelper.Invalid("Branch name is required.", txtBranchName);
        if (contact.Length > 0 && !Validation.IsValidPhMobile(contact))
            return DialogHelper.Invalid("Contact number must be an 11-digit PH number starting with 09 (e.g. 09171234567), or left blank.", txtContact);
        if (cboStatus.SelectedItem is null) return DialogHelper.Invalid("Select a status.", cboStatus);
        try
        {
            if (service.NameExists(name, branchId ?? 0)) return DialogHelper.Invalid($"A branch named \"{name}\" already exists.", txtBranchName);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not check for duplicates.", ex); return false; }
        return true;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;   // dialog stays open
        try
        {
            int managerId = Convert.ToInt32(cboManager.SelectedValue ?? 0);
            string address = txtAddress.Text.Trim(), contact = txtContact.Text.Trim();
            var branch = new Branch
            {
                BranchId = branchId ?? 0,
                BranchName = txtBranchName.Text.Trim(),
                Address = address.Length > 0 ? address : null,
                ContactNumber = contact.Length > 0 ? contact : null,
                ManagerUserId = managerId == 0 ? null : managerId,
                IsActive = cboStatus.Text == "Active",
            };
            if (!service.Save(branch))
            {
                MessageBox.Show("Nothing was saved: the branch no longer exists.", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;   // closes the dialog; the list page reloads
        }
        catch (DuplicateRecordException) { MessageBox.Show("A branch with that name already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the branch.", ex); }
    }
}
