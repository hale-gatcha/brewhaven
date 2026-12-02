namespace BrewHaven.WinForms.Forms.Customers;

/// <summary>
/// Pop-up for registering ("Register") and editing ("Update") a walk-in customer. New customers get an
/// auto-generated code (BH-00001) and 0 loyalty points. Contact number and email must not belong to another customer.
/// </summary>
public partial class CustomerDialog : Form
{
    private readonly CustomerService service = new();
    private readonly int? customerId;

    /// <summary>The new or edited customer's id after DialogResult.OK.</summary>
    public int SavedCustomerId { get; private set; }

    public CustomerDialog() : this(null) { }

    public CustomerDialog(int? customerId)
    {
        InitializeComponent();
        this.customerId = customerId;
        bool editing = customerId.HasValue;
        Text = editing ? "Edit Customer" : "Register Customer";
        lblTitle.Text = editing ? "Edit customer" : "Register walk-in customer";
        btnSave.Text = editing ? "Update" : "Register";
        lblCode.Text = editing ? "" : "A customer code is generated automatically. Loyalty points start at 0.";
        dtpBirthdate.MaxDate = DateTime.Today;
        dtpBirthdate.Value = DateTime.Today.AddYears(-25);
        dtpBirthdate.Checked = false;
    }

    private void CustomerDialog_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        if (customerId is int id && !LoadRecord(id)) { DialogHelper.CancelAfterLoad(this); return; }
        txtFullName.Focus();
    }

    private bool LoadRecord(int id)
    {
        try
        {
            Customer? c = service.Get(id);
            if (c is null)
            {
                MessageBox.Show("This customer no longer exists.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            lblCode.Text = $"Customer code: {c.CustomerCode}   ·   Loyalty points: {c.LoyaltyPoints:N0}";
            txtFullName.Text = c.FullName; txtContact.Text = c.ContactNumber ?? ""; txtEmail.Text = c.Email ?? "";
            if (c.Birthdate is DateTime b && b <= dtpBirthdate.MaxDate) { dtpBirthdate.Value = b; dtpBirthdate.Checked = true; }
            txtNotes.Text = (c.Notes ?? "").ReplaceLineEndings("\r\n");
            return true;
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not load the customer.", ex); return false; }
    }

    private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e) => DialogHelper.DigitsOnly(e);

    private void BtnSave_Click(object sender, EventArgs e)
    {
        string name = txtFullName.Text.Trim(), contact = txtContact.Text.Trim(), email = txtEmail.Text.Trim();
        if (CustomerService.ValidateBasic(name, contact, email) is string problem)
        {
            DialogHelper.Invalid(problem, problem.StartsWith("Full") ? txtFullName : problem.Contains("email") ? txtEmail : txtContact);
            return;
        }
        if (dtpBirthdate.Checked && dtpBirthdate.Value.Date > DateTime.Today) { DialogHelper.Invalid("Birthdate can't be in the future.", dtpBirthdate); return; }

        try
        {
            var conflicts = service.FindConflicts(contact, email.Length > 0 ? email : null, customerId ?? 0);
            if (conflicts.FirstOrDefault(c => c.SameContact) is { } sameContact)
            { DialogHelper.Invalid($"Contact number {contact} already belongs to {sameContact.FullName} ({sameContact.CustomerCode}).", txtContact); return; }
            if (conflicts.FirstOrDefault(c => c.SameEmail) is { } sameEmail)
            { DialogHelper.Invalid($"Email {email} already belongs to {sameEmail.FullName} ({sameEmail.CustomerCode}).", txtEmail); return; }

            var customer = new Customer
            {
                CustomerId = customerId ?? 0, FullName = name, ContactNumber = contact, Email = email.Length > 0 ? email : null,
                Birthdate = dtpBirthdate.Checked ? dtpBirthdate.Value.Date : null, Notes = txtNotes.Text.Trim(),
            };
            SavedCustomerId = service.Save(customer);
            if (SavedCustomerId == 0)
            { MessageBox.Show("Nothing was saved: the customer no longer exists.", "Not Saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            DialogResult = DialogResult.OK;
        }
        catch (DuplicateRecordException)
        {
            MessageBox.Show("That contact number or email is already used by another customer.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) { DialogHelper.ShowError("Could not save the customer.", ex); }
    }
}
