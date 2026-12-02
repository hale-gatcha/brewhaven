#nullable disable
namespace BrewHaven.WinForms.Forms.Orders
{
    partial class PaymentDialog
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
            this.tlpFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlItems = new System.Windows.Forms.Panel();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.flowPromo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPromo = new System.Windows.Forms.Label();
            this.pnlPromo = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboPromo = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowReward = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReward = new System.Windows.Forms.Label();
            this.pnlReward = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboReward = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblTotals = new System.Windows.Forms.Label();
            this.lblDue = new System.Windows.Forms.Label();
            this.flowMethod = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMethod = new System.Windows.Forms.Label();
            this.pnlMethod = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboMethod = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowTendered = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTendered = new System.Windows.Forms.Label();
            this.pnlTendered = new BrewHaven.WinForms.Controls.InputPanel();
            this.numTendered = new System.Windows.Forms.NumericUpDown();
            this.flowChange = new System.Windows.Forms.FlowLayoutPanel();
            this.lblChange = new System.Windows.Forms.Label();
            this.pnlChange = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtChange = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.flowCardType = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCardType = new System.Windows.Forms.Label();
            this.pnlCardType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboCardType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowLast4 = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLast4 = new System.Windows.Forms.Label();
            this.pnlLast4 = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCardLast4 = new System.Windows.Forms.TextBox();
            this.flowApproval = new System.Windows.Forms.FlowLayoutPanel();
            this.lblApproval = new System.Windows.Forms.Label();
            this.pnlApproval = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtApproval = new System.Windows.Forms.TextBox();
            this.flowProvider = new System.Windows.Forms.FlowLayoutPanel();
            this.lblProvider = new System.Windows.Forms.Label();
            this.pnlProvider = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboProvider = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowWalletRef = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWalletRef = new System.Windows.Forms.Label();
            this.pnlWalletRef = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtWalletRef = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.pnlItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.flowPromo.SuspendLayout();
            this.pnlPromo.SuspendLayout();
            this.flowReward.SuspendLayout();
            this.pnlReward.SuspendLayout();
            this.flowMethod.SuspendLayout();
            this.pnlMethod.SuspendLayout();
            this.flowTendered.SuspendLayout();
            this.pnlTendered.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTendered)).BeginInit();
            this.flowChange.SuspendLayout();
            this.pnlChange.SuspendLayout();
            this.flowCardType.SuspendLayout();
            this.pnlCardType.SuspendLayout();
            this.flowLast4.SuspendLayout();
            this.pnlLast4.SuspendLayout();
            this.flowApproval.SuspendLayout();
            this.pnlApproval.SuspendLayout();
            this.flowProvider.SuspendLayout();
            this.pnlProvider.SuspendLayout();
            this.flowWalletRef.SuspendLayout();
            this.pnlWalletRef.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.lblSummary, 0, 0);
            this.tlpFields.Controls.Add(this.pnlItems, 0, 1);
            this.tlpFields.Controls.Add(this.flowPromo, 0, 2);
            this.tlpFields.Controls.Add(this.flowReward, 1, 2);
            this.tlpFields.Controls.Add(this.lblTotals, 0, 3);
            this.tlpFields.Controls.Add(this.lblDue, 0, 4);
            this.tlpFields.Controls.Add(this.flowMethod, 0, 5);
            this.tlpFields.Controls.Add(this.flowTendered, 0, 6);
            this.tlpFields.Controls.Add(this.flowChange, 1, 6);
            this.tlpFields.Controls.Add(this.flowCardType, 0, 7);
            this.tlpFields.Controls.Add(this.flowLast4, 1, 7);
            this.tlpFields.Controls.Add(this.flowApproval, 0, 8);
            this.tlpFields.Controls.Add(this.flowProvider, 0, 9);
            this.tlpFields.Controls.Add(this.flowWalletRef, 1, 9);
            this.tlpFields.RowCount = 10;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.lblSummary, 2);
            this.tlpFields.SetColumnSpan(this.pnlItems, 2);
            this.tlpFields.SetColumnSpan(this.lblTotals, 2);
            this.tlpFields.SetColumnSpan(this.lblDue, 2);
            this.tlpFields.SetColumnSpan(this.flowApproval, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblSummary.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblSummary.Text = "";
            this.lblSummary.UseMnemonic = false;
            this.lblSummary.Name = "lblSummary";
            // 
            // pnlItems
            // 
            this.pnlItems.Controls.Add(this.dgvItems);
            this.pnlItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlItems.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlItems.Size = new System.Drawing.Size(638, 170);
            this.pnlItems.Name = "pnlItems";
            // 
            // dgvItems
            // 
            this.dgvItems.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.MultiSelect = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvItems_DataBindingComplete);
            // 
            // flowPromo
            // 
            this.flowPromo.Controls.Add(this.lblPromo);
            this.flowPromo.Controls.Add(this.pnlPromo);
            this.flowPromo.AutoSize = true;
            this.flowPromo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowPromo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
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
            this.lblPromo.Text = "APPLY PROMO (OPTIONAL)";
            this.lblPromo.UseMnemonic = false;
            this.lblPromo.Name = "lblPromo";
            // 
            // pnlPromo
            // 
            this.pnlPromo.Controls.Add(this.cboPromo);
            this.pnlPromo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPromo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPromo.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlPromo.Size = new System.Drawing.Size(310, 38);
            this.pnlPromo.Name = "pnlPromo";
            // 
            // cboPromo
            // 
            this.cboPromo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPromo.ItemHeight = 24;
            this.cboPromo.Name = "cboPromo";
            this.cboPromo.SelectedIndexChanged += new System.EventHandler(this.Totals_Changed);
            // 
            // flowReward
            // 
            this.flowReward.Controls.Add(this.lblReward);
            this.flowReward.Controls.Add(this.pnlReward);
            this.flowReward.AutoSize = true;
            this.flowReward.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowReward.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowReward.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowReward.WrapContents = false;
            this.flowReward.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowReward.Name = "flowReward";
            // 
            // lblReward
            // 
            this.lblReward.AutoSize = true;
            this.lblReward.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblReward.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReward.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblReward.Text = "REDEEM LOYALTY POINTS (OPTIONAL)";
            this.lblReward.UseMnemonic = false;
            this.lblReward.Name = "lblReward";
            // 
            // pnlReward
            // 
            this.pnlReward.Controls.Add(this.cboReward);
            this.pnlReward.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlReward.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReward.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlReward.Size = new System.Drawing.Size(310, 38);
            this.pnlReward.Name = "pnlReward";
            // 
            // cboReward
            // 
            this.cboReward.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboReward.ItemHeight = 24;
            this.cboReward.Name = "cboReward";
            this.cboReward.SelectedIndexChanged += new System.EventHandler(this.Totals_Changed);
            // 
            // lblTotals
            // 
            this.lblTotals.AutoSize = true;
            this.lblTotals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTotals.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblTotals.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblTotals.Text = "";
            this.lblTotals.UseMnemonic = false;
            this.lblTotals.Name = "lblTotals";
            // 
            // lblDue
            // 
            this.lblDue.AutoSize = true;
            this.lblDue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblDue.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblDue.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblDue.Text = "";
            this.lblDue.UseMnemonic = false;
            this.lblDue.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblDue.Name = "lblDue";
            // 
            // flowMethod
            // 
            this.flowMethod.Controls.Add(this.lblMethod);
            this.flowMethod.Controls.Add(this.pnlMethod);
            this.flowMethod.AutoSize = true;
            this.flowMethod.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowMethod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowMethod.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMethod.WrapContents = false;
            this.flowMethod.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowMethod.Name = "flowMethod";
            // 
            // lblMethod
            // 
            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblMethod.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMethod.Text = "PAYMENT METHOD *";
            this.lblMethod.UseMnemonic = false;
            this.lblMethod.Name = "lblMethod";
            // 
            // pnlMethod
            // 
            this.pnlMethod.Controls.Add(this.cboMethod);
            this.pnlMethod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlMethod.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMethod.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlMethod.Size = new System.Drawing.Size(310, 38);
            this.pnlMethod.Name = "pnlMethod";
            // 
            // cboMethod
            // 
            this.cboMethod.Items.AddRange(new object[] { "Cash", "Card", "E-Wallet" });
            this.cboMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboMethod.ItemHeight = 24;
            this.cboMethod.Name = "cboMethod";
            this.cboMethod.SelectedIndexChanged += new System.EventHandler(this.CboMethod_SelectedIndexChanged);
            // 
            // flowTendered
            // 
            this.flowTendered.Controls.Add(this.lblTendered);
            this.flowTendered.Controls.Add(this.pnlTendered);
            this.flowTendered.AutoSize = true;
            this.flowTendered.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTendered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowTendered.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTendered.WrapContents = false;
            this.flowTendered.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowTendered.Name = "flowTendered";
            // 
            // lblTendered
            // 
            this.lblTendered.AutoSize = true;
            this.lblTendered.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTendered.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTendered.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTendered.Text = "AMOUNT TENDERED (PHP) *";
            this.lblTendered.UseMnemonic = false;
            this.lblTendered.Name = "lblTendered";
            // 
            // pnlTendered
            // 
            this.pnlTendered.Controls.Add(this.numTendered);
            this.pnlTendered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTendered.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTendered.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlTendered.Size = new System.Drawing.Size(310, 36);
            this.pnlTendered.Name = "pnlTendered";
            // 
            // numTendered
            // 
            this.numTendered.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numTendered.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numTendered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numTendered.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numTendered.DecimalPlaces = 2;
            this.numTendered.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numTendered.ThousandsSeparator = true;
            this.numTendered.Name = "numTendered";
            this.numTendered.ValueChanged += new System.EventHandler(this.Totals_Changed);
            this.numTendered.KeyUp += new System.Windows.Forms.KeyEventHandler(this.NumTendered_KeyUp);
            // 
            // flowChange
            // 
            this.flowChange.Controls.Add(this.lblChange);
            this.flowChange.Controls.Add(this.pnlChange);
            this.flowChange.AutoSize = true;
            this.flowChange.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowChange.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowChange.WrapContents = false;
            this.flowChange.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowChange.Name = "flowChange";
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblChange.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblChange.Text = "CHANGE (PHP)";
            this.lblChange.UseMnemonic = false;
            this.lblChange.Name = "lblChange";
            // 
            // pnlChange
            // 
            this.pnlChange.Controls.Add(this.txtChange);
            this.pnlChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlChange.Margin = new System.Windows.Forms.Padding(0);
            this.pnlChange.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlChange.Size = new System.Drawing.Size(310, 36);
            this.pnlChange.Name = "pnlChange";
            // 
            // txtChange
            // 
            this.txtChange.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtChange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtChange.TabStop = false;
            this.txtChange.Name = "txtChange";
            // 
            // flowCardType
            // 
            this.flowCardType.Controls.Add(this.lblCardType);
            this.flowCardType.Controls.Add(this.pnlCardType);
            this.flowCardType.AutoSize = true;
            this.flowCardType.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCardType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowCardType.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCardType.WrapContents = false;
            this.flowCardType.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowCardType.Name = "flowCardType";
            // 
            // lblCardType
            // 
            this.lblCardType.AutoSize = true;
            this.lblCardType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCardType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCardType.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCardType.Text = "CARD TYPE *";
            this.lblCardType.UseMnemonic = false;
            this.lblCardType.Name = "lblCardType";
            // 
            // pnlCardType
            // 
            this.pnlCardType.Controls.Add(this.cboCardType);
            this.pnlCardType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCardType.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCardType.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlCardType.Size = new System.Drawing.Size(310, 38);
            this.pnlCardType.Name = "pnlCardType";
            // 
            // cboCardType
            // 
            this.cboCardType.Items.AddRange(new object[] { "Visa", "Mastercard", "JCB", "American Express", "BancNet Debit" });
            this.cboCardType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCardType.ItemHeight = 24;
            this.cboCardType.Name = "cboCardType";
            // 
            // flowLast4
            // 
            this.flowLast4.Controls.Add(this.lblLast4);
            this.flowLast4.Controls.Add(this.pnlLast4);
            this.flowLast4.AutoSize = true;
            this.flowLast4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowLast4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowLast4.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLast4.WrapContents = false;
            this.flowLast4.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowLast4.Name = "flowLast4";
            // 
            // lblLast4
            // 
            this.lblLast4.AutoSize = true;
            this.lblLast4.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblLast4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblLast4.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblLast4.Text = "LAST 4 DIGITS *";
            this.lblLast4.UseMnemonic = false;
            this.lblLast4.Name = "lblLast4";
            // 
            // pnlLast4
            // 
            this.pnlLast4.Controls.Add(this.txtCardLast4);
            this.pnlLast4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlLast4.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLast4.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlLast4.Size = new System.Drawing.Size(310, 36);
            this.pnlLast4.Name = "pnlLast4";
            // 
            // txtCardLast4
            // 
            this.txtCardLast4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCardLast4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCardLast4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCardLast4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCardLast4.MaxLength = 4;
            this.txtCardLast4.PlaceholderText = "e.g. 4821";
            this.txtCardLast4.Name = "txtCardLast4";
            this.txtCardLast4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DigitsOnly_KeyPress);
            // 
            // flowApproval
            // 
            this.flowApproval.Controls.Add(this.lblApproval);
            this.flowApproval.Controls.Add(this.pnlApproval);
            this.flowApproval.AutoSize = true;
            this.flowApproval.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowApproval.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowApproval.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowApproval.WrapContents = false;
            this.flowApproval.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowApproval.Name = "flowApproval";
            // 
            // lblApproval
            // 
            this.lblApproval.AutoSize = true;
            this.lblApproval.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblApproval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblApproval.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblApproval.Text = "APPROVAL REFERENCE NO. *";
            this.lblApproval.UseMnemonic = false;
            this.lblApproval.Name = "lblApproval";
            // 
            // pnlApproval
            // 
            this.pnlApproval.Controls.Add(this.txtApproval);
            this.pnlApproval.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlApproval.Margin = new System.Windows.Forms.Padding(0);
            this.pnlApproval.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlApproval.Size = new System.Drawing.Size(638, 36);
            this.pnlApproval.Name = "pnlApproval";
            // 
            // txtApproval
            // 
            this.txtApproval.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtApproval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApproval.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtApproval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtApproval.MaxLength = 50;
            this.txtApproval.Name = "txtApproval";
            // 
            // flowProvider
            // 
            this.flowProvider.Controls.Add(this.lblProvider);
            this.flowProvider.Controls.Add(this.pnlProvider);
            this.flowProvider.AutoSize = true;
            this.flowProvider.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowProvider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowProvider.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowProvider.WrapContents = false;
            this.flowProvider.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowProvider.Name = "flowProvider";
            // 
            // lblProvider
            // 
            this.lblProvider.AutoSize = true;
            this.lblProvider.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblProvider.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblProvider.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblProvider.Text = "PROVIDER *";
            this.lblProvider.UseMnemonic = false;
            this.lblProvider.Name = "lblProvider";
            // 
            // pnlProvider
            // 
            this.pnlProvider.Controls.Add(this.cboProvider);
            this.pnlProvider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlProvider.Margin = new System.Windows.Forms.Padding(0);
            this.pnlProvider.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlProvider.Size = new System.Drawing.Size(310, 38);
            this.pnlProvider.Name = "pnlProvider";
            // 
            // cboProvider
            // 
            this.cboProvider.Items.AddRange(new object[] { "GCash", "Maya" });
            this.cboProvider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboProvider.ItemHeight = 24;
            this.cboProvider.Name = "cboProvider";
            // 
            // flowWalletRef
            // 
            this.flowWalletRef.Controls.Add(this.lblWalletRef);
            this.flowWalletRef.Controls.Add(this.pnlWalletRef);
            this.flowWalletRef.AutoSize = true;
            this.flowWalletRef.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowWalletRef.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowWalletRef.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowWalletRef.WrapContents = false;
            this.flowWalletRef.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowWalletRef.Name = "flowWalletRef";
            // 
            // lblWalletRef
            // 
            this.lblWalletRef.AutoSize = true;
            this.lblWalletRef.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblWalletRef.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblWalletRef.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblWalletRef.Text = "REFERENCE NUMBER *";
            this.lblWalletRef.UseMnemonic = false;
            this.lblWalletRef.Name = "lblWalletRef";
            // 
            // pnlWalletRef
            // 
            this.pnlWalletRef.Controls.Add(this.txtWalletRef);
            this.pnlWalletRef.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlWalletRef.Margin = new System.Windows.Forms.Padding(0);
            this.pnlWalletRef.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlWalletRef.Size = new System.Drawing.Size(310, 36);
            this.pnlWalletRef.Name = "pnlWalletRef";
            // 
            // txtWalletRef
            // 
            this.txtWalletRef.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtWalletRef.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtWalletRef.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtWalletRef.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtWalletRef.MaxLength = 50;
            this.txtWalletRef.Name = "txtWalletRef";
            // 
            // flowButtons
            // 
            this.flowButtons.Controls.Add(this.btnSave);
            this.flowButtons.Controls.Add(this.btnCancel);
            this.flowButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flowButtons.Size = new System.Drawing.Size(644, 46);
            this.flowButtons.Name = "flowButtons";
            // 
            // btnSave
            // 
            this.btnSave.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.Text = "Pay";
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.BtnPay_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancel.Size = new System.Drawing.Size(100, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Ghost;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTitle.Size = new System.Drawing.Size(644, 44);
            this.lblTitle.Text = "Payment";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // PaymentDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(740, 860);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Payment";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "PaymentDialog";
            this.Load += new System.EventHandler(this.PaymentDialog_Load);
            this.Shown += new System.EventHandler(this.PaymentDialog_Shown);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlWalletRef.ResumeLayout(false);
            this.pnlWalletRef.PerformLayout();
            this.flowWalletRef.ResumeLayout(false);
            this.flowWalletRef.PerformLayout();
            this.pnlProvider.ResumeLayout(false);
            this.pnlProvider.PerformLayout();
            this.flowProvider.ResumeLayout(false);
            this.flowProvider.PerformLayout();
            this.pnlApproval.ResumeLayout(false);
            this.pnlApproval.PerformLayout();
            this.flowApproval.ResumeLayout(false);
            this.flowApproval.PerformLayout();
            this.pnlLast4.ResumeLayout(false);
            this.pnlLast4.PerformLayout();
            this.flowLast4.ResumeLayout(false);
            this.flowLast4.PerformLayout();
            this.pnlCardType.ResumeLayout(false);
            this.pnlCardType.PerformLayout();
            this.flowCardType.ResumeLayout(false);
            this.flowCardType.PerformLayout();
            this.pnlChange.ResumeLayout(false);
            this.pnlChange.PerformLayout();
            this.flowChange.ResumeLayout(false);
            this.flowChange.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTendered)).EndInit();
            this.pnlTendered.ResumeLayout(false);
            this.pnlTendered.PerformLayout();
            this.flowTendered.ResumeLayout(false);
            this.flowTendered.PerformLayout();
            this.pnlMethod.ResumeLayout(false);
            this.pnlMethod.PerformLayout();
            this.flowMethod.ResumeLayout(false);
            this.flowMethod.PerformLayout();
            this.pnlReward.ResumeLayout(false);
            this.pnlReward.PerformLayout();
            this.flowReward.ResumeLayout(false);
            this.flowReward.PerformLayout();
            this.pnlPromo.ResumeLayout(false);
            this.pnlPromo.PerformLayout();
            this.flowPromo.ResumeLayout(false);
            this.flowPromo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlItems.ResumeLayout(false);
            this.pnlItems.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Panel pnlItems;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.FlowLayoutPanel flowPromo;
        private System.Windows.Forms.Label lblPromo;
        private BrewHaven.WinForms.Controls.InputPanel pnlPromo;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboPromo;
        private System.Windows.Forms.FlowLayoutPanel flowReward;
        private System.Windows.Forms.Label lblReward;
        private BrewHaven.WinForms.Controls.InputPanel pnlReward;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboReward;
        private System.Windows.Forms.Label lblTotals;
        private System.Windows.Forms.Label lblDue;
        private System.Windows.Forms.FlowLayoutPanel flowMethod;
        private System.Windows.Forms.Label lblMethod;
        private BrewHaven.WinForms.Controls.InputPanel pnlMethod;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboMethod;
        private System.Windows.Forms.FlowLayoutPanel flowTendered;
        private System.Windows.Forms.Label lblTendered;
        private BrewHaven.WinForms.Controls.InputPanel pnlTendered;
        private System.Windows.Forms.NumericUpDown numTendered;
        private System.Windows.Forms.FlowLayoutPanel flowChange;
        private System.Windows.Forms.Label lblChange;
        private BrewHaven.WinForms.Controls.InputPanel pnlChange;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtChange;
        private System.Windows.Forms.FlowLayoutPanel flowCardType;
        private System.Windows.Forms.Label lblCardType;
        private BrewHaven.WinForms.Controls.InputPanel pnlCardType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboCardType;
        private System.Windows.Forms.FlowLayoutPanel flowLast4;
        private System.Windows.Forms.Label lblLast4;
        private BrewHaven.WinForms.Controls.InputPanel pnlLast4;
        private System.Windows.Forms.TextBox txtCardLast4;
        private System.Windows.Forms.FlowLayoutPanel flowApproval;
        private System.Windows.Forms.Label lblApproval;
        private BrewHaven.WinForms.Controls.InputPanel pnlApproval;
        private System.Windows.Forms.TextBox txtApproval;
        private System.Windows.Forms.FlowLayoutPanel flowProvider;
        private System.Windows.Forms.Label lblProvider;
        private BrewHaven.WinForms.Controls.InputPanel pnlProvider;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboProvider;
        private System.Windows.Forms.FlowLayoutPanel flowWalletRef;
        private System.Windows.Forms.Label lblWalletRef;
        private BrewHaven.WinForms.Controls.InputPanel pnlWalletRef;
        private System.Windows.Forms.TextBox txtWalletRef;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
