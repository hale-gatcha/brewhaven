using System.Data;

namespace BrewHaven.WinForms.Forms.Customers;

/// <summary>
/// Manager page "View Customer History" (read-only): pick a customer (search by name, contact or email), then see their
/// preferences and past orders. Double-click an order for its items and payment.
/// </summary>
public partial class CustomerHistoryForm : Form
{
    private readonly CustomerService service = new();
    private DataTable customers = new();

    public CustomerHistoryForm()
    {
        InitializeComponent();
    }

    private void CustomerHistoryForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadCustomers();
    }

    private void LoadCustomers()
    {
        try
        {
            customers = service.GetPickerList();
            dgvCustomers.DataSource = customers;
            FilterCustomers();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load customers.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtSearch_TextChanged(object sender, EventArgs e) => FilterCustomers();

    private void FilterCustomers()
    {
        try { customers.DefaultView.RowFilter = Ui.ContainsFilter(txtSearch.Text, "FullName", "ContactNumber", "Email"); }
        catch (Exception) { customers.DefaultView.RowFilter = ""; }
    }

    private void DgvCustomers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (string hidden in new[] { "CustomerId", "Email" }) if (dgvCustomers.Columns.Contains(hidden)) dgvCustomers.Columns[hidden]!.Visible = false;
        if (dgvCustomers.Columns.Contains("FullName")) dgvCustomers.Columns["FullName"]!.HeaderText = "CUSTOMER";
        if (dgvCustomers.Columns.Contains("ContactNumber")) dgvCustomers.Columns["ContactNumber"]!.HeaderText = "CONTACT";
    }

    private void DgvCustomers_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow?.Cells["CustomerId"].Value is not int id) return;
        try
        {
            Customer? c = service.Get(id);
            if (c is null) return;
            lblCustomer.Text = $"{c.FullName}   ·   {c.CustomerCode}   ·   {c.LoyaltyPoints:N0} points";
            lblPreferences.Text = service.DescribePreferences(c);
            dgvOrders.DataSource = service.GetOrderHistory(id);
        }
        catch (Exception ex) { MessageBox.Show($"Could not load the customer's history.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void DgvOrders_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvOrders.Columns;
        if (c.Contains("Date")) c["Date"]!.DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
        if (c.Contains("Total")) { c["Total"]!.DefaultCellStyle.Format = "N2"; c["Total"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
        if (c.Contains("Items")) c["Items"]!.FillWeight = 240;
        if (c.Contains("Order No")) c["Order No"]!.FillWeight = 60;
        foreach (DataGridViewColumn col in c) col.HeaderText = col.HeaderText.ToUpperInvariant();
    }

    private void DgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvOrders.Rows[e.RowIndex].Cells["Order No"].Value is int id)
        {
            using var dialog = new OrderDetailsDialog(id);
            dialog.ShowDialog(Ui.DialogOwner(this));
        }
    }
}
