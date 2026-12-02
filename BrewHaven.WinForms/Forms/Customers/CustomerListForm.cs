using System.Data;

namespace BrewHaven.WinForms.Forms.Customers;

/// <summary>Staff page "Customer Registration": walk-in customers with Search + Register Customer and per-row Edit / Archive.</summary>
public partial class CustomerListForm : Form, IFilterablePage
{
    private readonly CustomerService service = new();
    private DataTable table = new();
    private DateTime? registeredSinceUtc;   // set when opened from "Customers Registered Today"

    public CustomerListForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvCustomers);
    }

    /// <summary>Opened from the Staff "Customers Registered Today" card: only today's registrations, with a removable chip.</summary>
    public void ApplyFilter(PageFilter filter)
    {
        if (filter.Kind != PageFilter.RegisteredToday) return;
        registeredSinceUtc = DateTime.Today.ToUniversalTime();   // Customers.CreatedAt is UTC
        FilterChipBar.Show(this, filter.ChipText, () => { registeredSinceUtc = null; ApplySearch(); });
    }

    private void CustomerListForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            table = service.GetList();
            dgvCustomers.DataSource = table;
            ApplySearch();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load customers.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        string search = Ui.ContainsFilter(txtSearch.Text, "Code", "Full Name", "Contact", "Email");
        string today = registeredSinceUtc is DateTime since
            ? $"Registered >= #{since.ToString("MM/dd/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)}#" : "";
        try { table.DefaultView.RowFilter = string.Join(" AND ", new[] { search.Length > 0 ? $"({search})" : "", today }.Where(p => p.Length > 0)); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
        lblCount.Text = $"{table.DefaultView.Count} of {table.Rows.Count} customers";
    }

    private void DgvCustomers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvCustomers.Columns;
        if (c.Contains("CustomerId")) c["CustomerId"]!.Visible = false;
        if (c.Contains("Birthdate")) c["Birthdate"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (c.Contains("Registered")) c["Registered"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (c.Contains("Points")) c["Points"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        if (c.Contains("Full Name")) c["Full Name"]!.FillWeight = 140;
        if (c.Contains("Email")) c["Email"]!.FillWeight = 150;
        foreach (DataGridViewColumn col in c) if (col is not DataGridViewButtonColumn) col.HeaderText = col.HeaderText.ToUpperInvariant();
    }

    private int? RowId(int rowIndex) => rowIndex >= 0 ? dgvCustomers.Rows[rowIndex].Cells["CustomerId"].Value as int? : null;

    private void DgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex < 0 || RowId(e.RowIndex) is not int id) return;
        if (dgvCustomers.Columns[e.ColumnIndex] == colEdit) OpenDialog(id);
        else if (dgvCustomers.Columns[e.ColumnIndex] == colArchive) ArchiveRow(e.RowIndex, id);
    }

    private void DgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (!Ui.IsRowButton(dgvCustomers, e.ColumnIndex) && RowId(e.RowIndex) is int id) OpenDialog(id);
    }

    private void BtnRegister_Click(object sender, EventArgs e) => OpenDialog(null);

    private void OpenDialog(int? customerId)
    {
        using var dialog = new CustomerDialog(customerId);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadData();
    }

    private void ArchiveRow(int rowIndex, int id)
    {
        DataGridViewRow row = dgvCustomers.Rows[rowIndex];
        string contact = row.Cells["Contact"].Value?.ToString() ?? "";
        string label = $"Customer: {row.Cells["Full Name"].Value}" + (contact.Length > 0 ? $" ({contact})" : "");
        if (!ArchivePrompt.Ask(this, label, out string? reason)) return;
        try
        {
            if (service.Archive(id, reason)) ArchivePrompt.Done(label);
            else ArchivePrompt.NotArchived(label);
            LoadData();
        }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(ex.Message, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        catch (Exception ex) { DialogHelper.ShowError("Could not archive the customer.", ex); }
    }
}
