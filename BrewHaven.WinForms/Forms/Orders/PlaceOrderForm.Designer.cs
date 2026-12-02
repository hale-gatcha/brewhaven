#nullable disable
namespace BrewHaven.WinForms.Forms.Orders
{
    partial class PlaceOrderForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlMenuCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.flowSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblMenuHint = new System.Windows.Forms.Label();
            this.flowCategories = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCatAll = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCatCoffee = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCatNonCoffee = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCatTea = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCatPastries = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCatMeals = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCatAddons = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlOrderCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colMinus = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colPlus = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colRemove = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.flowOptions = new System.Windows.Forms.FlowLayoutPanel();
            this.flowBranch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowCustomerRow = new System.Windows.Forms.FlowLayoutPanel();
            this.flowCustomer = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlCustomer = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboCustomer = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.btnNewCustomer = new BrewHaven.WinForms.Controls.RoundedButton();
            this.flowTypeRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblOrderType = new System.Windows.Forms.Label();
            this.rdoDineIn = new System.Windows.Forms.RadioButton();
            this.rdoTakeout = new System.Windows.Forms.RadioButton();
            this.lblTable = new System.Windows.Forms.Label();
            this.pnlTable = new BrewHaven.WinForms.Controls.InputPanel();
            this.numTable = new System.Windows.Forms.NumericUpDown();
            this.flowPromo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPromo = new System.Windows.Forms.Label();
            this.pnlPromo = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboPromo = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.pnlTotals = new System.Windows.Forms.Panel();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.flowCartButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPlaceOrder = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnClearCart = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlMenuCard.SuspendLayout();
            this.flowMenu.SuspendLayout();
            this.flowSearch.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.flowCategories.SuspendLayout();
            this.pnlSpacer.SuspendLayout();
            this.pnlOrderCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.flowOptions.SuspendLayout();
            this.flowBranch.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.flowCustomerRow.SuspendLayout();
            this.flowCustomer.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.flowTypeRow.SuspendLayout();
            this.pnlTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTable)).BeginInit();
            this.flowPromo.SuspendLayout();
            this.pnlPromo.SuspendLayout();
            this.pnlTotals.SuspendLayout();
            this.flowCartButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenuCard
            // 
            this.pnlMenuCard.Controls.Add(this.flowMenu);
            this.pnlMenuCard.Controls.Add(this.flowSearch);
            this.pnlMenuCard.Controls.Add(this.flowCategories);
            this.pnlMenuCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlMenuCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlMenuCard.Name = "pnlMenuCard";
            // 
            // flowMenu
            // 
            this.flowMenu.AutoScroll = true;
            this.flowMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowMenu.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flowMenu.Name = "flowMenu";
            // 
            // flowSearch
            // 
            this.flowSearch.Controls.Add(this.lblSearch);
            this.flowSearch.Controls.Add(this.pnlSearch);
            this.flowSearch.Controls.Add(this.lblMenuHint);
            this.flowSearch.AutoSize = true;
            this.flowSearch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowSearch.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.flowSearch.Name = "flowSearch";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblSearch.Text = "SEARCH";
            this.lblSearch.UseMnemonic = false;
            this.lblSearch.Name = "lblSearch";
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlSearch.Size = new System.Drawing.Size(270, 36);
            this.pnlSearch.Name = "pnlSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSearch.PlaceholderText = "Search the menu...";
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
            // 
            // lblMenuHint
            // 
            this.lblMenuHint.AutoSize = true;
            this.lblMenuHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMenuHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblMenuHint.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.lblMenuHint.Text = "Click an item to add it to the cart.";
            this.lblMenuHint.UseMnemonic = false;
            this.lblMenuHint.Name = "lblMenuHint";
            // 
            // flowCategories
            // 
            this.flowCategories.Controls.Add(this.btnCatAll);
            this.flowCategories.Controls.Add(this.btnCatCoffee);
            this.flowCategories.Controls.Add(this.btnCatNonCoffee);
            this.flowCategories.Controls.Add(this.btnCatTea);
            this.flowCategories.Controls.Add(this.btnCatPastries);
            this.flowCategories.Controls.Add(this.btnCatMeals);
            this.flowCategories.Controls.Add(this.btnCatAddons);
            this.flowCategories.AutoSize = true;
            this.flowCategories.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowCategories.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowCategories.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flowCategories.Name = "flowCategories";
            // 
            // btnCatAll
            // 
            this.btnCatAll.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.btnCatAll.Size = new System.Drawing.Size(70, 34);
            this.btnCatAll.Text = "All";
            this.btnCatAll.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCatAll.Name = "btnCatAll";
            this.btnCatAll.Click += new System.EventHandler(this.CategoryButton_Click);
            // 
            // btnCatCoffee
            // 
            this.btnCatCoffee.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.btnCatCoffee.Size = new System.Drawing.Size(92, 34);
            this.btnCatCoffee.Text = "Coffee";
            this.btnCatCoffee.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCatCoffee.Name = "btnCatCoffee";
            this.btnCatCoffee.Click += new System.EventHandler(this.CategoryButton_Click);
            // 
            // btnCatNonCoffee
            // 
            this.btnCatNonCoffee.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.btnCatNonCoffee.Size = new System.Drawing.Size(120, 34);
            this.btnCatNonCoffee.Text = "Non-Coffee";
            this.btnCatNonCoffee.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCatNonCoffee.Name = "btnCatNonCoffee";
            this.btnCatNonCoffee.Click += new System.EventHandler(this.CategoryButton_Click);
            // 
            // btnCatTea
            // 
            this.btnCatTea.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.btnCatTea.Size = new System.Drawing.Size(70, 34);
            this.btnCatTea.Text = "Tea";
            this.btnCatTea.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCatTea.Name = "btnCatTea";
            this.btnCatTea.Click += new System.EventHandler(this.CategoryButton_Click);
            // 
            // btnCatPastries
            // 
            this.btnCatPastries.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.btnCatPastries.Size = new System.Drawing.Size(100, 34);
            this.btnCatPastries.Text = "Pastries";
            this.btnCatPastries.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCatPastries.Name = "btnCatPastries";
            this.btnCatPastries.Click += new System.EventHandler(this.CategoryButton_Click);
            // 
            // btnCatMeals
            // 
            this.btnCatMeals.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.btnCatMeals.Size = new System.Drawing.Size(90, 34);
            this.btnCatMeals.Text = "Meals";
            this.btnCatMeals.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCatMeals.Name = "btnCatMeals";
            this.btnCatMeals.Click += new System.EventHandler(this.CategoryButton_Click);
            // 
            // btnCatAddons
            // 
            this.btnCatAddons.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
            this.btnCatAddons.Size = new System.Drawing.Size(100, 34);
            this.btnCatAddons.Text = "Add-ons";
            this.btnCatAddons.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCatAddons.Name = "btnCatAddons";
            this.btnCatAddons.Click += new System.EventHandler(this.CategoryButton_Click);
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSpacer.Size = new System.Drawing.Size(16, 16);
            this.pnlSpacer.Name = "pnlSpacer";
            // 
            // pnlOrderCard
            // 
            this.pnlOrderCard.Controls.Add(this.dgvCart);
            this.pnlOrderCard.Controls.Add(this.lblCartTitle);
            this.pnlOrderCard.Controls.Add(this.flowOptions);
            this.pnlOrderCard.Controls.Add(this.pnlTotals);
            this.pnlOrderCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlOrderCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlOrderCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlOrderCard.Size = new System.Drawing.Size(480, 640);
            this.pnlOrderCard.Name = "pnlOrderCard";
            // 
            // dgvCart
            // 
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMinus, this.colPlus, this.colRemove });
            this.dgvCart.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.MultiSelect = false;
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCart_CellClick);
            this.dgvCart.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvCart_DataBindingComplete);
            // 
            // colMinus
            // 
            this.colMinus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colMinus.HeaderText = "";
            this.colMinus.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colMinus.Tag = "Secondary";
            this.colMinus.Text = "−";
            this.colMinus.UseColumnTextForButtonValue = true;
            this.colMinus.Width = 34;
            this.colMinus.Name = "colMinus";
            // 
            // colPlus
            // 
            this.colPlus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colPlus.HeaderText = "";
            this.colPlus.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colPlus.Tag = "Secondary";
            this.colPlus.Text = "+";
            this.colPlus.UseColumnTextForButtonValue = true;
            this.colPlus.Width = 34;
            this.colPlus.Name = "colPlus";
            // 
            // colRemove
            // 
            this.colRemove.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colRemove.HeaderText = "";
            this.colRemove.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colRemove.Tag = "Danger";
            this.colRemove.Text = "×";
            this.colRemove.UseColumnTextForButtonValue = true;
            this.colRemove.Width = 38;
            this.colRemove.Name = "colRemove";
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblCartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblCartTitle.Size = new System.Drawing.Size(300, 30);
            this.lblCartTitle.Text = "Cart  (click a drink's size to switch Regular / Large)";
            this.lblCartTitle.UseMnemonic = false;
            this.lblCartTitle.Name = "lblCartTitle";
            // 
            // flowOptions
            // 
            this.flowOptions.Controls.Add(this.flowBranch);
            this.flowOptions.Controls.Add(this.flowCustomerRow);
            this.flowOptions.Controls.Add(this.flowTypeRow);
            this.flowOptions.Controls.Add(this.flowPromo);
            this.flowOptions.AutoSize = true;
            this.flowOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowOptions.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowOptions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowOptions.WrapContents = false;
            this.flowOptions.Name = "flowOptions";
            // 
            // flowBranch
            // 
            this.flowBranch.Controls.Add(this.lblBranch);
            this.flowBranch.Controls.Add(this.pnlBranch);
            this.flowBranch.AutoSize = true;
            this.flowBranch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowBranch.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowBranch.WrapContents = false;
            this.flowBranch.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowBranch.Name = "flowBranch";
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblBranch.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblBranch.Text = "BRANCH";
            this.lblBranch.UseMnemonic = false;
            this.lblBranch.Name = "lblBranch";
            // 
            // pnlBranch
            // 
            this.pnlBranch.Controls.Add(this.cboBranch);
            this.pnlBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlBranch.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBranch.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlBranch.Size = new System.Drawing.Size(440, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.ItemHeight = 24;
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.SelectedIndexChanged += new System.EventHandler(this.CboBranch_SelectedIndexChanged);
            // 
            // flowCustomerRow
            // 
            this.flowCustomerRow.Controls.Add(this.flowCustomer);
            this.flowCustomerRow.Controls.Add(this.btnNewCustomer);
            this.flowCustomerRow.AutoSize = true;
            this.flowCustomerRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowCustomerRow.Margin = new System.Windows.Forms.Padding(0);
            this.flowCustomerRow.WrapContents = false;
            this.flowCustomerRow.Name = "flowCustomerRow";
            // 
            // flowCustomer
            // 
            this.flowCustomer.Controls.Add(this.lblCustomer);
            this.flowCustomer.Controls.Add(this.pnlCustomer);
            this.flowCustomer.AutoSize = true;
            this.flowCustomer.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowCustomer.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCustomer.WrapContents = false;
            this.flowCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowCustomer.Name = "flowCustomer";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCustomer.Text = "CUSTOMER";
            this.lblCustomer.UseMnemonic = false;
            this.lblCustomer.Name = "lblCustomer";
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.Controls.Add(this.cboCustomer);
            this.pnlCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCustomer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCustomer.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlCustomer.Size = new System.Drawing.Size(330, 38);
            this.pnlCustomer.Name = "pnlCustomer";
            // 
            // cboCustomer
            // 
            this.cboCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCustomer.ItemHeight = 24;
            this.cboCustomer.Name = "cboCustomer";
            // 
            // btnNewCustomer
            // 
            this.btnNewCustomer.Margin = new System.Windows.Forms.Padding(0, 22, 0, 0);
            this.btnNewCustomer.Size = new System.Drawing.Size(92, 38);
            this.btnNewCustomer.Text = "+ New";
            this.btnNewCustomer.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnNewCustomer.Name = "btnNewCustomer";
            this.btnNewCustomer.Click += new System.EventHandler(this.BtnNewCustomer_Click);
            // 
            // flowTypeRow
            // 
            this.flowTypeRow.Controls.Add(this.lblOrderType);
            this.flowTypeRow.Controls.Add(this.rdoDineIn);
            this.flowTypeRow.Controls.Add(this.rdoTakeout);
            this.flowTypeRow.Controls.Add(this.lblTable);
            this.flowTypeRow.Controls.Add(this.pnlTable);
            this.flowTypeRow.AutoSize = true;
            this.flowTypeRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowTypeRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.flowTypeRow.WrapContents = false;
            this.flowTypeRow.Name = "flowTypeRow";
            // 
            // lblOrderType
            // 
            this.lblOrderType.AutoSize = true;
            this.lblOrderType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblOrderType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblOrderType.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblOrderType.Text = "ORDER TYPE";
            this.lblOrderType.UseMnemonic = false;
            this.lblOrderType.Name = "lblOrderType";
            // 
            // rdoDineIn
            // 
            this.rdoDineIn.AutoSize = true;
            this.rdoDineIn.Checked = true;
            this.rdoDineIn.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.rdoDineIn.Text = "Dine-in";
            this.rdoDineIn.TabStop = true;
            this.rdoDineIn.Name = "rdoDineIn";
            this.rdoDineIn.CheckedChanged += new System.EventHandler(this.RdoDineIn_CheckedChanged);
            // 
            // rdoTakeout
            // 
            this.rdoTakeout.AutoSize = true;
            this.rdoTakeout.Margin = new System.Windows.Forms.Padding(0, 6, 18, 0);
            this.rdoTakeout.Text = "Takeout";
            this.rdoTakeout.Name = "rdoTakeout";
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTable.Margin = new System.Windows.Forms.Padding(0, 10, 8, 0);
            this.lblTable.Text = "TABLE NO.";
            this.lblTable.UseMnemonic = false;
            this.lblTable.Name = "lblTable";
            // 
            // pnlTable
            // 
            this.pnlTable.Controls.Add(this.numTable);
            this.pnlTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTable.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlTable.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlTable.Size = new System.Drawing.Size(70, 36);
            this.pnlTable.Name = "pnlTable";
            // 
            // numTable
            // 
            this.numTable.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numTable.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numTable.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTable.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTable.Name = "numTable";
            // 
            // flowPromo
            // 
            this.flowPromo.Controls.Add(this.lblPromo);
            this.flowPromo.Controls.Add(this.pnlPromo);
            this.flowPromo.AutoSize = true;
            this.flowPromo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowPromo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowPromo.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPromo.WrapContents = false;
            this.flowPromo.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowPromo.Name = "flowPromo";
            // 
            // lblPromo
            // 
            this.lblPromo.AutoSize = true;
            this.lblPromo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPromo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPromo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPromo.Text = "PROMO";
            this.lblPromo.UseMnemonic = false;
            this.lblPromo.Name = "lblPromo";
            // 
            // pnlPromo
            // 
            this.pnlPromo.Controls.Add(this.cboPromo);
            this.pnlPromo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPromo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPromo.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlPromo.Size = new System.Drawing.Size(440, 38);
            this.pnlPromo.Name = "pnlPromo";
            // 
            // cboPromo
            // 
            this.cboPromo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPromo.ItemHeight = 24;
            this.cboPromo.Name = "cboPromo";
            this.cboPromo.SelectedIndexChanged += new System.EventHandler(this.CboPromo_SelectedIndexChanged);
            // 
            // pnlTotals
            // 
            this.pnlTotals.Controls.Add(this.lblSubtotal);
            this.pnlTotals.Controls.Add(this.lblDiscount);
            this.pnlTotals.Controls.Add(this.lblTotal);
            this.pnlTotals.Controls.Add(this.flowCartButtons);
            this.pnlTotals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTotals.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotals.Size = new System.Drawing.Size(448, 150);
            this.pnlTotals.Name = "pnlTotals";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblSubtotal.Location = new System.Drawing.Point(0, 10);
            this.lblSubtotal.Text = "Subtotal:";
            this.lblSubtotal.UseMnemonic = false;
            this.lblSubtotal.Name = "lblSubtotal";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDiscount.Location = new System.Drawing.Point(0, 32);
            this.lblDiscount.Text = "Discount:";
            this.lblDiscount.UseMnemonic = false;
            this.lblDiscount.Name = "lblDiscount";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTotal.Location = new System.Drawing.Point(0, 56);
            this.lblTotal.Text = "Total:";
            this.lblTotal.UseMnemonic = false;
            this.lblTotal.Name = "lblTotal";
            // 
            // flowCartButtons
            // 
            this.flowCartButtons.Controls.Add(this.btnPlaceOrder);
            this.flowCartButtons.Controls.Add(this.btnClearCart);
            this.flowCartButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowCartButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowCartButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowCartButtons.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flowCartButtons.Size = new System.Drawing.Size(448, 52);
            this.flowCartButtons.Name = "flowCartButtons";
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnPlaceOrder.Size = new System.Drawing.Size(200, 44);
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Click += new System.EventHandler(this.BtnPlaceOrder_Click);
            // 
            // btnClearCart
            // 
            this.btnClearCart.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnClearCart.Size = new System.Drawing.Size(100, 38);
            this.btnClearCart.Text = "Clear";
            this.btnClearCart.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Ghost;
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Click += new System.EventHandler(this.BtnClearCart_Click);
            // 
            // PlaceOrderForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlMenuCard);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.pnlOrderCard);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Browse Menu and Place Order";
            this.Name = "PlaceOrderForm";
            this.Load += new System.EventHandler(this.PlaceOrderForm_Load);
            this.flowCartButtons.ResumeLayout(false);
            this.flowCartButtons.PerformLayout();
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            this.pnlPromo.ResumeLayout(false);
            this.pnlPromo.PerformLayout();
            this.flowPromo.ResumeLayout(false);
            this.flowPromo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTable)).EndInit();
            this.pnlTable.ResumeLayout(false);
            this.pnlTable.PerformLayout();
            this.flowTypeRow.ResumeLayout(false);
            this.flowTypeRow.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.flowCustomer.ResumeLayout(false);
            this.flowCustomer.PerformLayout();
            this.flowCustomerRow.ResumeLayout(false);
            this.flowCustomerRow.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowBranch.ResumeLayout(false);
            this.flowBranch.PerformLayout();
            this.flowOptions.ResumeLayout(false);
            this.flowOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlOrderCard.ResumeLayout(false);
            this.pnlOrderCard.PerformLayout();
            this.pnlSpacer.ResumeLayout(false);
            this.pnlSpacer.PerformLayout();
            this.flowCategories.ResumeLayout(false);
            this.flowCategories.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.flowSearch.ResumeLayout(false);
            this.flowSearch.PerformLayout();
            this.flowMenu.ResumeLayout(false);
            this.flowMenu.PerformLayout();
            this.pnlMenuCard.ResumeLayout(false);
            this.pnlMenuCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlMenuCard;
        private System.Windows.Forms.FlowLayoutPanel flowMenu;
        private System.Windows.Forms.FlowLayoutPanel flowSearch;
        private System.Windows.Forms.Label lblSearch;
        private BrewHaven.WinForms.Controls.InputPanel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblMenuHint;
        private System.Windows.Forms.FlowLayoutPanel flowCategories;
        private BrewHaven.WinForms.Controls.RoundedButton btnCatAll;
        private BrewHaven.WinForms.Controls.RoundedButton btnCatCoffee;
        private BrewHaven.WinForms.Controls.RoundedButton btnCatNonCoffee;
        private BrewHaven.WinForms.Controls.RoundedButton btnCatTea;
        private BrewHaven.WinForms.Controls.RoundedButton btnCatPastries;
        private BrewHaven.WinForms.Controls.RoundedButton btnCatMeals;
        private BrewHaven.WinForms.Controls.RoundedButton btnCatAddons;
        private System.Windows.Forms.Panel pnlSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlOrderCard;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewButtonColumn colMinus;
        private System.Windows.Forms.DataGridViewButtonColumn colPlus;
        private System.Windows.Forms.DataGridViewButtonColumn colRemove;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.FlowLayoutPanel flowOptions;
        private System.Windows.Forms.FlowLayoutPanel flowBranch;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.FlowLayoutPanel flowCustomerRow;
        private System.Windows.Forms.FlowLayoutPanel flowCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private BrewHaven.WinForms.Controls.InputPanel pnlCustomer;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboCustomer;
        private BrewHaven.WinForms.Controls.RoundedButton btnNewCustomer;
        private System.Windows.Forms.FlowLayoutPanel flowTypeRow;
        private System.Windows.Forms.Label lblOrderType;
        private System.Windows.Forms.RadioButton rdoDineIn;
        private System.Windows.Forms.RadioButton rdoTakeout;
        private System.Windows.Forms.Label lblTable;
        private BrewHaven.WinForms.Controls.InputPanel pnlTable;
        private System.Windows.Forms.NumericUpDown numTable;
        private System.Windows.Forms.FlowLayoutPanel flowPromo;
        private System.Windows.Forms.Label lblPromo;
        private BrewHaven.WinForms.Controls.InputPanel pnlPromo;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboPromo;
        private System.Windows.Forms.Panel pnlTotals;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.FlowLayoutPanel flowCartButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnPlaceOrder;
        private BrewHaven.WinForms.Controls.RoundedButton btnClearCart;
    }
}
