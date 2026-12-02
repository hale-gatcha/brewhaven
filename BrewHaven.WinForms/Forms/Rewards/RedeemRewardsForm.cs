using System.Data;

namespace BrewHaven.WinForms.Forms.Rewards;

/// <summary>
/// Manager page "Redeem Rewards": pick a customer, see their points, pick an available reward / points promo and Redeem
/// (confirmation pop-up + redemption code). Redemption history below with search and date filter.
/// </summary>
public partial class RedeemRewardsForm : Form
{
    private readonly RewardService service = new();
    private DataTable customers = new(), history = new();

    public RedeemRewardsForm()
    {
        InitializeComponent();
        dtpFrom.Value = DateTime.Today.AddMonths(-1); dtpTo.Value = DateTime.Today;
    }

    private void RedeemRewardsForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        LoadCustomers(); LoadRewards(); LoadHistory();
    }

    private static void Filter(DataTable table, string term, params string[] columns)
    {
        try { table.DefaultView.RowFilter = Ui.ContainsFilter(term, columns); }
        catch (Exception) { table.DefaultView.RowFilter = ""; }
    }

    private int? SelectedCustomerId() => dgvCustomers.CurrentRow?.Cells["CustomerId"].Value as int?;

    private void LoadCustomers()
    {
        try
        {
            int? keep = SelectedCustomerId();
            customers = service.GetCustomers();
            dgvCustomers.DataSource = customers;
            Filter(customers, txtCustomerSearch.Text, "FullName", "ContactNumber", "Email");
            if (keep is int id)
                foreach (DataGridViewRow row in dgvCustomers.Rows)
                    if (row.Cells["CustomerId"].Value is int rid && rid == id) { dgvCustomers.CurrentCell = row.Cells["FullName"]; break; }
            ShowBalance();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load customers.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void LoadRewards()
    {
        try { dgvRewards.DataSource = service.GetAvailable(); }
        catch (Exception ex) { MessageBox.Show($"Could not load rewards.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void LoadHistory()
    {
        if (dtpTo.Value.Date < dtpFrom.Value.Date)
        {
            MessageBox.Show("'To' must be on or after 'From'.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            history = service.GetHistory(dtpFrom.Value.Date, dtpTo.Value.Date);
            dgvHistory.DataSource = history;
            Filter(history, txtHistorySearch.Text, "Code", "Customer", "Item", "Processed By");
        }
        catch (Exception ex) { MessageBox.Show($"Could not load redemption history.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void TxtCustomerSearch_TextChanged(object sender, EventArgs e) => Filter(customers, txtCustomerSearch.Text, "FullName", "ContactNumber", "Email");

    private void TxtHistorySearch_TextChanged(object sender, EventArgs e) => Filter(history, txtHistorySearch.Text, "Code", "Customer", "Item", "Processed By");

    private void BtnApply_Click(object sender, EventArgs e) => LoadHistory();

    private void DgvCustomers_SelectionChanged(object sender, EventArgs e) => ShowBalance();

    private void DgvRewards_SelectionChanged(object sender, EventArgs e) =>
        btnRedeem.Enabled = SelectedCustomerId() is not null && dgvRewards.CurrentRow is not null;

    private void DgvCustomers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (string hidden in new[] { "CustomerId", "Email", "LoyaltyPoints" }) if (dgvCustomers.Columns.Contains(hidden)) dgvCustomers.Columns[hidden]!.Visible = false;
        if (dgvCustomers.Columns.Contains("FullName")) dgvCustomers.Columns["FullName"]!.HeaderText = "CUSTOMER";
        if (dgvCustomers.Columns.Contains("ContactNumber")) dgvCustomers.Columns["ContactNumber"]!.HeaderText = "CONTACT";
    }

    private void DgvRewards_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvRewards.Columns.Contains("ItemId")) dgvRewards.Columns["ItemId"]!.Visible = false;
        if (dgvRewards.Columns.Contains("Valid Until")) dgvRewards.Columns["Valid Until"]!.DefaultCellStyle.Format = "MMM d, yyyy";
        if (dgvRewards.Columns.Contains("Points Required")) dgvRewards.Columns["Points Required"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        foreach (DataGridViewColumn c in dgvRewards.Columns) c.HeaderText = c.HeaderText.ToUpperInvariant();
    }

    private void DgvHistory_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvHistory.Columns.Contains("Date")) dgvHistory.Columns["Date"]!.DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
        foreach (DataGridViewColumn c in dgvHistory.Columns) c.HeaderText = c.HeaderText.ToUpperInvariant();
    }

    private void ShowBalance()
    {
        if (dgvCustomers.CurrentRow is not { } row || row.Cells["CustomerId"].Value is not int)
        {
            lblBalance.Text = "Select a customer to see their points";
            btnRedeem.Enabled = false;
            return;
        }
        lblBalance.Text = $"{row.Cells["FullName"].Value}:  {(row.Cells["LoyaltyPoints"].Value is int pts ? pts : 0):N0} points";
        btnRedeem.Enabled = dgvRewards.CurrentRow is not null;
        dgvRewards.Invalidate();
    }

    private void BtnRedeem_Click(object sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow is not { } customer || customer.Cells["CustomerId"].Value is not int customerId)
        { MessageBox.Show("Select a customer first.", "Redeem", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (dgvRewards.CurrentRow is not { } reward)
        { MessageBox.Show("Select a reward or promo.", "Redeem", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

        string name = customer.Cells["FullName"].Value?.ToString() ?? "";
        int balance = customer.Cells["LoyaltyPoints"].Value is int b ? b : 0;
        if (reward.Cells["Kind"].Value is not string kind || reward.Cells["ItemId"].Value is not int itemId) return;
        int points = reward.Cells["Points Required"].Value is int p ? p : 0;

        using var dialog = new RedeemConfirmDialog(customerId, name, balance, kind, itemId,
            reward.Cells["Name"].Value?.ToString() ?? "", reward.Cells["Benefit"].Value?.ToString() ?? "", points);
        if (dialog.ShowDialog(Ui.DialogOwner(this)) != DialogResult.OK) return;

        MessageBox.Show(
            $"Redemption successful.\n\nRedemption code:  {dialog.RedemptionCode}\n" +
            $"Customer:  {name}\n{kind}:  {reward.Cells["Name"].Value}  ({reward.Cells["Benefit"].Value})\n" +
            $"Points deducted:  {points:N0}\nRemaining balance:  {dialog.RemainingPoints:N0} points\n\n" +
            "Give the code to the customer.",
            "Redemption Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadCustomers(); LoadRewards(); LoadHistory();
    }
}
