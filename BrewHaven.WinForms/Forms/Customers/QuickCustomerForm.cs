namespace BrewHaven.WinForms.Forms.Customers;

/// <summary>
/// Staff page "Record Customer Information": quick entry of a customer's name, contact and email (Save / Clear), plus the
/// recently recorded customers with Edit / Archive. If the contact or email already exists, offers to update that customer instead.
/// </summary>
public partial class QuickCustomerForm : Form
{
    private readonly CustomerService service = new();

    public QuickCustomerForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvRecent);
    }

    private void QuickCustomerForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadRecent();
        txtName.Focus();
    }

    private void LoadRecent()
    {
        try { dgvRecent.DataSource = service.GetRecent(); }
        catch (Exception ex) { MessageBox.Show($"Could not load customers.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void DgvRecent_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvRecent.Columns.Contains("CustomerId")) dgvRecent.Columns["CustomerId"]!.Visible = false;
        if (dgvRecent.Columns.Contains("Recorded")) dgvRecent.Columns["Recorded"]!.DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
        foreach (DataGridViewColumn col in dgvRecent.Columns) if (col is not DataGridViewButtonColumn) col.HeaderText = col.HeaderText.ToUpperInvariant();
    }

    private void DigitsOnly_KeyPress(object sender, KeyPressEventArgs e) => DialogHelper.DigitsOnly(e);

    private void Entry_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Save(); }
    }

    private void BtnSave_Click(object sender, EventArgs e) => Save();

    private void BtnClear_Click(object sender, EventArgs e) => ClearFields();

    private void ClearFields()
    {
        txtName.Clear(); txtContact.Clear(); txtEmail.Clear(); txtName.Focus();
    }

    private void Save()
    {
        string name = txtName.Text.Trim(), contact = txtContact.Text.Trim(), email = txtEmail.Text.Trim();
        if (CustomerService.ValidateBasic(name, contact, email) is string problem)
        {
            MessageBox.Show(problem, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            (problem.StartsWith("Full") ? txtName : problem.Contains("email") ? txtEmail : txtContact).Focus();
            return;
        }
        try
        {
            var conflicts = service.FindConflicts(contact, email.Length > 0 ? email : null, 0);
            if (conflicts.Count > 1)
            {
                MessageBox.Show($"This contact number and email belong to two different customers ({string.Join(" and ", conflicts.Select(c => $"{c.FullName} ({c.CustomerCode})"))}). " +
                                "Check the details, or edit those records from the list.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (conflicts.Count == 1)
            {
                var existing = conflicts[0];
                string matched = existing.SameContact && existing.SameEmail ? "contact number and email" : existing.SameContact ? "contact number" : "email";
                if (MessageBox.Show($"A customer with this {matched} already exists: {existing.FullName} ({existing.CustomerCode}).\n\n" +
                                    "Update that customer's name, contact number and email with what you entered?",
                        "Customer Already Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                service.UpdateBasic(existing.CustomerId, name, contact, email.Length > 0 ? email : null);
                MessageBox.Show($"{name} ({existing.CustomerCode}) was updated.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                int id = service.Save(new Customer { FullName = name, ContactNumber = contact, Email = email.Length > 0 ? email : null });
                string code = service.Get(id)?.CustomerCode ?? "";
                MessageBox.Show($"{name} was recorded as {code}.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            ClearFields();
            LoadRecent();
        }
        catch (DuplicateRecordException)
        {
            MessageBox.Show("That contact number or email is already used by another customer.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) { MessageBox.Show($"Could not save the customer.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void DgvRecent_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvRecent.Rows[e.RowIndex].Cells["CustomerId"].Value is not int id) return;
        if (dgvRecent.Columns[e.ColumnIndex] == colEdit) Edit(id);
        else if (dgvRecent.Columns[e.ColumnIndex] == colArchive) ArchiveRow(e.RowIndex, id);
    }

    private void Edit(int id)
    {
        using var dialog = new CustomerDialog(id);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadRecent();
    }

    private void ArchiveRow(int rowIndex, int id)
    {
        DataGridViewRow row = dgvRecent.Rows[rowIndex];
        string contact = row.Cells["Contact"].Value?.ToString() ?? "";
        string label = $"Customer: {row.Cells["Name"].Value}" + (contact.Length > 0 ? $" ({contact})" : "");
        if (!ArchivePrompt.Ask(this, label, out string? reason)) return;
        try
        {
            if (service.Archive(id, reason)) ArchivePrompt.Done(label);
            else ArchivePrompt.NotArchived(label);
            LoadRecent();
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not archive the customer.", ex); }
    }
}
