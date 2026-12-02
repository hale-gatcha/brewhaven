using System.Data;
using System.Drawing;

namespace BrewHaven.WinForms.Forms.Orders;

/// <summary>
/// Staff page "Browse Menu and Place Order": browse the menu (category buttons + search, item cards) and build a cart
/// (size, +/- quantity, remove), choose Dine-in (table no.) / Takeout, customer or walk-in guest, and a promo.
/// "Place Order" opens the payment pop-up right away; the order is saved (as Paid) only when the payment succeeds.
/// Unavailable and out-of-stock items can't be ordered.
/// </summary>
public partial class PlaceOrderForm : Form
{
    private sealed class CartLine
    {
        public int MenuItemId; public string Name = ""; public string Category = ""; public decimal BasePrice; public string Size = "-"; public int Qty;
        public decimal UnitPrice => BasePrice + (Size == "Large" ? OrderRules.LargeUpcharge : 0m);
        public decimal LineTotal => UnitPrice * Qty;
    }

    private readonly OrderService service = new();
    private readonly List<CartLine> cart = [];
    private DataTable menu = new();
    private string category = "All";
    private bool loading;

    public PlaceOrderForm()
    {
        InitializeComponent();
        Ui.StyleRowButtons(dgvCart);
        // Runs after StyleRowButtons' handler (which moves the buttons to the end), so the cart reads: Item | Size | − Qty + | Price | Total | ×
        dgvCart.DataBindingComplete += (_, _) => ArrangeCartColumns();
    }

    private IEnumerable<RoundedButton> CategoryButtons => flowCategories.Controls.OfType<RoundedButton>();

    private int BranchId => Convert.ToInt32(cboBranch.SelectedValue ?? 0);

    private void PlaceOrderForm_Load(object sender, EventArgs e)
    {
        FontHelper.ApplyToAll(this);
        StyleCategoryButtons();
        try { DatabaseService.EnsureSchema(); } catch (Exception ex) { MessageBox.Show($"Could not prepare the database.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        LoadBranches(); LoadCustomers(); LoadMenu(); LoadPromos(); RenderCart();
    }

    private void StyleCategoryButtons()
    {
        foreach (RoundedButton b in CategoryButtons)
        {
            bool active = b.Text == category;
            b.Variant = active ? ButtonVariant.Primary : ButtonVariant.Secondary;
        }
    }

    private void CategoryButton_Click(object sender, EventArgs e)
    {
        category = ((Control)sender).Text;
        StyleCategoryButtons();
        RenderMenu();
    }

    // ---- Loading ----------------------------------------------------------------------------------

    private void LoadBranches()
    {
        loading = true;
        try
        {
            DataTable branches = service.GetActiveBranches();
            cboBranch.DisplayMember = "BranchName"; cboBranch.ValueMember = "BranchId"; cboBranch.DataSource = branches;
            if (Session.CurrentUser?.BranchId is int mine && branches.Select($"BranchId = {mine}").Length > 0)
            {
                cboBranch.SelectedValue = mine;
                cboBranch.Enabled = false;   // staff assigned to a branch always order for that branch
            }
        }
        catch (Exception ex) { MessageBox.Show($"Could not load branches.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { loading = false; }
    }

    private void LoadCustomers(int? select = null)
    {
        try
        {
            DataTable customers = service.GetCustomerOptions();
            DataRow guest = customers.NewRow(); guest["CustomerId"] = 0; guest["Display"] = "Walk-in guest";
            customers.Rows.InsertAt(guest, 0);
            cboCustomer.DisplayMember = "Display"; cboCustomer.ValueMember = "CustomerId"; cboCustomer.DataSource = customers;
            cboCustomer.SelectedValue = select ?? 0;
        }
        catch (Exception ex) { MessageBox.Show($"Could not load customers.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void LoadMenu()
    {
        try
        {
            menu = service.GetMenuWithStock(BranchId);
            RenderMenu();
        }
        catch (Exception ex) { MessageBox.Show($"Could not load the menu.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void LoadPromos()
    {
        try
        {
            DataTable promos = service.GetOrderPromos(BranchId);
            foreach (DataColumn column in promos.Columns) column.AllowDBNull = true;   // the "No promo" row leaves DiscountType empty
            DataRow none = promos.NewRow(); none["PromotionId"] = 0; none["Name"] = "No promo";
            promos.Rows.InsertAt(none, 0);
            cboPromo.DisplayMember = "Name"; cboPromo.ValueMember = "PromotionId"; cboPromo.DataSource = promos;
        }
        catch (Exception ex) { MessageBox.Show($"Could not load promos.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void CboBranch_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!loading) { LoadMenu(); LoadPromos(); }
    }

    // ---- Menu cards (one card per menu item, created from the data) ----------------------------------------

    private void TxtSearch_TextChanged(object sender, EventArgs e) => RenderMenu();

    private void RenderMenu()
    {
        string term = txtSearch.Text.Trim();
        flowMenu.SuspendLayout();
        foreach (Control old in flowMenu.Controls.Cast<Control>().ToList()) { flowMenu.Controls.Remove(old); old.Dispose(); }
        int shown = 0;
        foreach (DataRow r in menu.Rows)
        {
            string cat = (string)r["Category"], name = (string)r["ItemName"], description = (string)r["Description"];
            if (category != "All" && !string.Equals(cat, category, StringComparison.OrdinalIgnoreCase)) continue;
            if (term.Length > 0 && !name.Contains(term, StringComparison.OrdinalIgnoreCase) && !description.Contains(term, StringComparison.OrdinalIgnoreCase)) continue;
            var card = new MenuCard((int)r["MenuItemId"], name, cat, (decimal)r["Price"], description, (bool)r["IsAvailable"], r["Stock"] as int?);
            card.Click += (_, _) => AddToCart(card);
            flowMenu.Controls.Add(card);
            shown++;
        }
        if (shown == 0)
            flowMenu.Controls.Add(new Label { Text = menu.Rows.Count == 0 ? "The menu is empty. Ask a manager to add menu items." : "No items match.", AutoSize = true, Font = Ui.Body, ForeColor = Ui.Muted, Margin = new Padding(4, 8, 0, 0) });
        flowMenu.ResumeLayout(true);
    }

    private int? StockFor(int menuItemId) =>
        menu.Rows.Cast<DataRow>().Where(r => (int)r["MenuItemId"] == menuItemId).Select(r => r["Stock"] as int?).FirstOrDefault();

    private int QtyInCart(int menuItemId) => cart.Where(l => l.MenuItemId == menuItemId).Sum(l => l.Qty);

    private bool HasStockFor(int menuItemId, string name, int extra)
    {
        if (StockFor(menuItemId) is int stock && QtyInCart(menuItemId) + extra > stock)
        {
            MessageBox.Show(stock <= 0 ? $"{name} is out of stock." : $"Only {stock} {name} left in stock.", "Not Enough Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
        return true;
    }

    private void AddToCart(MenuCard card)
    {
        if (!card.CanOrder)
        {
            MessageBox.Show($"{card.ItemName} is {card.StatusText.ToLowerInvariant()} and can't be ordered right now.", "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!HasStockFor(card.MenuItemId, card.ItemName, 1)) return;
        string size = OrderRules.SizedCategories.Contains(card.Category) ? "Regular" : "-";
        CartLine? line = cart.FirstOrDefault(l => l.MenuItemId == card.MenuItemId && l.Size == size);
        if (line is null) cart.Add(new CartLine { MenuItemId = card.MenuItemId, Name = card.ItemName, Category = card.Category, BasePrice = card.Price, Size = size, Qty = 1 });
        else line.Qty++;
        RenderCart();
    }

    // ---- Cart ---------------------------------------------------------------------------------------

    private decimal Subtotal() => cart.Sum(l => l.LineTotal);

    private decimal Discount() =>
        cboPromo.SelectedItem is DataRowView p && Convert.ToInt32(p["PromotionId"]) != 0
            ? OrderRules.PromoDiscount((string)p["DiscountType"], Convert.ToDecimal(p["DiscountValue"]), Subtotal()) : 0m;

    private void CboPromo_SelectedIndexChanged(object sender, EventArgs e) => RenderCart();

    private void RdoDineIn_CheckedChanged(object sender, EventArgs e) => numTable.Enabled = rdoDineIn.Checked;

    private void RenderCart()
    {
        var table = new DataTable();
        table.Columns.Add("Line", typeof(int)); table.Columns.Add("Item"); table.Columns.Add("Size");
        table.Columns.Add("Qty", typeof(int)); table.Columns.Add("Price", typeof(decimal)); table.Columns.Add("Total", typeof(decimal));
        for (int i = 0; i < cart.Count; i++)
            table.Rows.Add(i, cart[i].Name, cart[i].Size, cart[i].Qty, cart[i].UnitPrice, cart[i].LineTotal);
        dgvCart.DataSource = table;

        decimal subtotal = Subtotal(), discount = Discount();
        lblSubtotal.Text = $"Subtotal:  PHP {subtotal:N2}   ({cart.Sum(l => l.Qty)} item(s))";
        lblDiscount.Text = $"Discount:  PHP {discount:N2}";
        lblTotal.Text = $"Total:  PHP {Math.Max(0m, subtotal - discount):N2}";
        btnPlaceOrder.Enabled = cart.Count > 0;
    }

    private void DgvCart_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        var c = dgvCart.Columns;
        if (c.Contains("Line")) c["Line"]!.Visible = false;
        var tight = new Padding(4, 0, 4, 0);
        foreach (string money in new[] { "Price", "Total" })
            if (c[money] is DataGridViewColumn m)
            {
                m.DefaultCellStyle.Format = "N2";
                m.DefaultCellStyle.Alignment = m.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                m.DefaultCellStyle.Padding = m.HeaderCell.Style.Padding = tight;
                m.FillWeight = 70; m.MinimumWidth = 64;
            }
        if (c["Qty"] is DataGridViewColumn q)   // fixed and narrow: it sits between the − and + buttons
        {
            q.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; q.Width = 40;
            q.DefaultCellStyle.Alignment = q.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            q.DefaultCellStyle.Padding = q.HeaderCell.Style.Padding = Padding.Empty;
        }
        if (c["Size"] is DataGridViewColumn s)   // fits "Regular" / "Large"
        {
            s.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; s.Width = 74;
            s.DefaultCellStyle.Padding = s.HeaderCell.Style.Padding = tight;
        }
        if (c["Item"] is DataGridViewColumn item) { item.FillWeight = 140; item.MinimumWidth = 90; }
    }

    /// <summary>Puts − and + on either side of Qty and the remove (×) button last.</summary>
    private void ArrangeCartColumns()
    {
        string[] order = ["Item", "Size", "colMinus", "Qty", "colPlus", "Price", "Total", "colRemove"];
        int index = 0;
        foreach (string name in order)
            if (dgvCart.Columns[name] is DataGridViewColumn column) column.DisplayIndex = index++;
        if (dgvCart.Columns["Line"] is DataGridViewColumn line) line.DisplayIndex = dgvCart.Columns.Count - 1;
    }

    private void DgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvCart.Rows[e.RowIndex].Cells["Line"].Value is not int index || index >= cart.Count) return;
        CartLine line = cart[index];
        DataGridViewColumn column = dgvCart.Columns[e.ColumnIndex];
        if (column == colPlus)
        {
            if (!HasStockFor(line.MenuItemId, line.Name, 1)) return;
            line.Qty++;
        }
        else if (column == colMinus)
        {
            if (--line.Qty <= 0) cart.RemoveAt(index);
        }
        else if (column == colRemove) cart.RemoveAt(index);
        else if (column.Name == "Size")
        {
            if (line.Size == "-") return;   // not a drink
            string newSize = line.Size == "Regular" ? "Large" : "Regular";
            CartLine? same = cart.FirstOrDefault(l => l != line && l.MenuItemId == line.MenuItemId && l.Size == newSize);
            if (same is not null) { same.Qty += line.Qty; cart.Remove(line); }   // merge with the existing line of that size
            else line.Size = newSize;
        }
        else return;
        RenderCart();
    }

    private void BtnClearCart_Click(object sender, EventArgs e)
    {
        if (cart.Count > 0 && MessageBox.Show("Clear the cart?", "Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        { cart.Clear(); RenderCart(); }
    }

    // ---- Customer / order ---------------------------------------------------------------------------

    private void BtnNewCustomer_Click(object sender, EventArgs e)
    {
        using var dialog = new CustomerDialog();
        if (dialog.ShowDialog(Ui.DialogOwner(this)) == DialogResult.OK) LoadCustomers(dialog.SavedCustomerId);
    }

    /// <summary>
    /// Place Order: validate, then go straight to the payment pop-up. Nothing is saved here; the payment pop-up saves
    /// the order, payment, stock and points together. Cancel leaves the cart untouched.
    /// </summary>
    private void BtnPlaceOrder_Click(object sender, EventArgs e)
    {
        // a) Validate
        if (cart.Count == 0) { MessageBox.Show("Add at least one item to the cart.", "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (BranchId == 0) { MessageBox.Show("Select a branch.", "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning); cboBranch.Focus(); return; }
        if (!rdoDineIn.Checked && !rdoTakeout.Checked) { MessageBox.Show("Choose Dine-in or Takeout.", "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (rdoDineIn.Checked && numTable.Value < 1) { MessageBox.Show("Enter the table number for dine-in.", "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning); numTable.Focus(); return; }
        if (cboCustomer.SelectedValue is null) { MessageBox.Show("Select a customer or \"Walk-in guest\".", "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning); cboCustomer.Focus(); return; }

        int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
        int promoId = cboPromo.SelectedValue is null ? 0 : Convert.ToInt32(cboPromo.SelectedValue);
        var lines = cart.Select(l => new OrderDraftLine(l.MenuItemId, l.Name, l.Size == "-" ? null : l.Size, l.Qty, l.UnitPrice)).ToList();

        try
        {
            service.CheckAvailability(BranchId, lines);   // unavailable / out-of-stock check (nothing is saved)
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Can't Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            LoadMenu();   // refresh the cards so the item shows as unavailable / out of stock
            return;
        }
        catch (Exception ex) { MessageBox.Show($"Could not check the items.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

        int points = 0;
        string customerName = "Walk-in guest";
        if (customerId != 0)
        {
            try
            {
                Customer? c = service.GetCustomer(customerId);
                if (c is null) { MessageBox.Show("That customer no longer exists. Choose another.", "Place Order", MessageBoxButtons.OK, MessageBoxIcon.Warning); LoadCustomers(); return; }
                points = c.LoyaltyPoints; customerName = $"{c.FullName} ({c.CustomerCode})";
            }
            catch (Exception ex) { MessageBox.Show($"Could not load the customer.\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        }

        var draft = new OrderDraft
        {
            BranchId = BranchId, BranchName = cboBranch.Text,
            CustomerId = customerId == 0 ? null : customerId, CustomerName = customerName, CustomerPoints = points,
            OrderType = rdoDineIn.Checked ? "Dine-In" : "Takeout", TableNumber = rdoDineIn.Checked ? (int)numTable.Value : null,
            PromotionId = promoId == 0 ? null : promoId, Lines = lines
        };

        // b) Payment pop-up right away. Cancel = nothing saved, cart kept as it is.
        int orderId; decimal change;
        using (var payment = new PaymentDialog(draft))
        {
            if (payment.ShowDialog(Ui.DialogOwner(this)) != DialogResult.OK) return;
            orderId = payment.OrderId; change = payment.ChangeGiven;
        }

        // c) Paid: receipt, then reset the page for the next customer.
        MessageBox.Show($"Payment complete. Order #{orderId} is paid." + (change > 0 ? $"\n\nChange: PHP {change:N2}" : ""),
            "Payment Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ReceiptPrinter.ShowReceipt(Ui.DialogOwner(this), orderId);

        cart.Clear();
        rdoDineIn.Checked = true; numTable.Value = 1;
        LoadCustomers();            // points changed
        cboPromo.SelectedIndex = 0;
        RenderCart();
        LoadMenu();                 // stock changed
    }
}
