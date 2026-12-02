#nullable disable
namespace BrewHaven.WinForms.Forms.Inventory
{
    partial class InventoryDialog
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
            this.flowItemName = new System.Windows.Forms.FlowLayoutPanel();
            this.lblItemName = new System.Windows.Forms.Label();
            this.pnlItemName = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.flowCategory = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategory = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.flowUnit = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUnit = new System.Windows.Forms.Label();
            this.pnlUnit = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.flowQuantity = new System.Windows.Forms.FlowLayoutPanel();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.pnlQuantity = new BrewHaven.WinForms.Controls.InputPanel();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.flowReorder = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReorder = new System.Windows.Forms.Label();
            this.pnlReorder = new BrewHaven.WinForms.Controls.InputPanel();
            this.numReorder = new System.Windows.Forms.NumericUpDown();
            this.flowUnitCost = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.pnlUnitCost = new BrewHaven.WinForms.Controls.InputPanel();
            this.numUnitCost = new System.Windows.Forms.NumericUpDown();
            this.flowBranch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowSupplier = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.pnlSupplier = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.flowMenuItem = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMenuItem = new System.Windows.Forms.Label();
            this.pnlMenuItem = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboMenuItem = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowItemName.SuspendLayout();
            this.pnlItemName.SuspendLayout();
            this.flowCategory.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.flowUnit.SuspendLayout();
            this.pnlUnit.SuspendLayout();
            this.flowQuantity.SuspendLayout();
            this.pnlQuantity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.flowReorder.SuspendLayout();
            this.pnlReorder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorder)).BeginInit();
            this.flowUnitCost.SuspendLayout();
            this.pnlUnitCost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitCost)).BeginInit();
            this.flowBranch.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.flowSupplier.SuspendLayout();
            this.pnlSupplier.SuspendLayout();
            this.flowMenuItem.SuspendLayout();
            this.pnlMenuItem.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.flowItemName, 0, 0);
            this.tlpFields.Controls.Add(this.flowCategory, 1, 0);
            this.tlpFields.Controls.Add(this.flowUnit, 0, 1);
            this.tlpFields.Controls.Add(this.flowQuantity, 1, 1);
            this.tlpFields.Controls.Add(this.flowReorder, 0, 2);
            this.tlpFields.Controls.Add(this.flowUnitCost, 1, 2);
            this.tlpFields.Controls.Add(this.flowBranch, 0, 3);
            this.tlpFields.Controls.Add(this.flowSupplier, 1, 3);
            this.tlpFields.Controls.Add(this.flowMenuItem, 0, 4);
            this.tlpFields.Controls.Add(this.lblNote, 0, 5);
            this.tlpFields.RowCount = 6;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.flowMenuItem, 2);
            this.tlpFields.SetColumnSpan(this.lblNote, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
            // 
            // flowItemName
            // 
            this.flowItemName.Controls.Add(this.lblItemName);
            this.flowItemName.Controls.Add(this.pnlItemName);
            this.flowItemName.AutoSize = true;
            this.flowItemName.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowItemName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowItemName.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowItemName.WrapContents = false;
            this.flowItemName.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowItemName.Name = "flowItemName";
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblItemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblItemName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblItemName.Text = "ITEM NAME *";
            this.lblItemName.UseMnemonic = false;
            this.lblItemName.Name = "lblItemName";
            // 
            // pnlItemName
            // 
            this.pnlItemName.Controls.Add(this.txtItemName);
            this.pnlItemName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlItemName.Margin = new System.Windows.Forms.Padding(0);
            this.pnlItemName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlItemName.Size = new System.Drawing.Size(310, 36);
            this.pnlItemName.Name = "pnlItemName";
            // 
            // txtItemName
            // 
            this.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtItemName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtItemName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtItemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtItemName.MaxLength = 100;
            this.txtItemName.Name = "txtItemName";
            // 
            // flowCategory
            // 
            this.flowCategory.Controls.Add(this.lblCategory);
            this.flowCategory.Controls.Add(this.pnlCategory);
            this.flowCategory.AutoSize = true;
            this.flowCategory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowCategory.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCategory.WrapContents = false;
            this.flowCategory.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowCategory.Name = "flowCategory";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCategory.Text = "CATEGORY *";
            this.lblCategory.UseMnemonic = false;
            this.lblCategory.Name = "lblCategory";
            // 
            // pnlCategory
            // 
            this.pnlCategory.Controls.Add(this.txtCategory);
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCategory.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCategory.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlCategory.Size = new System.Drawing.Size(310, 36);
            this.pnlCategory.Name = "pnlCategory";
            // 
            // txtCategory
            // 
            this.txtCategory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCategory.MaxLength = 40;
            this.txtCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtCategory.Name = "txtCategory";
            // 
            // flowUnit
            // 
            this.flowUnit.Controls.Add(this.lblUnit);
            this.flowUnit.Controls.Add(this.pnlUnit);
            this.flowUnit.AutoSize = true;
            this.flowUnit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowUnit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowUnit.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowUnit.WrapContents = false;
            this.flowUnit.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowUnit.Name = "flowUnit";
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblUnit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblUnit.Text = "UNIT *";
            this.lblUnit.UseMnemonic = false;
            this.lblUnit.Name = "lblUnit";
            // 
            // pnlUnit
            // 
            this.pnlUnit.Controls.Add(this.txtUnit);
            this.pnlUnit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlUnit.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUnit.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlUnit.Size = new System.Drawing.Size(310, 36);
            this.pnlUnit.Name = "pnlUnit";
            // 
            // txtUnit
            // 
            this.txtUnit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUnit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUnit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtUnit.MaxLength = 20;
            this.txtUnit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtUnit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtUnit.Name = "txtUnit";
            // 
            // flowQuantity
            // 
            this.flowQuantity.Controls.Add(this.lblQuantity);
            this.flowQuantity.Controls.Add(this.pnlQuantity);
            this.flowQuantity.AutoSize = true;
            this.flowQuantity.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowQuantity.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowQuantity.WrapContents = false;
            this.flowQuantity.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowQuantity.Name = "flowQuantity";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblQuantity.Text = "STARTING QUANTITY";
            this.lblQuantity.UseMnemonic = false;
            this.lblQuantity.Name = "lblQuantity";
            // 
            // pnlQuantity
            // 
            this.pnlQuantity.Controls.Add(this.numQuantity);
            this.pnlQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.pnlQuantity.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlQuantity.Size = new System.Drawing.Size(310, 36);
            this.pnlQuantity.Name = "pnlQuantity";
            // 
            // numQuantity
            // 
            this.numQuantity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numQuantity.ThousandsSeparator = true;
            this.numQuantity.Name = "numQuantity";
            // 
            // flowReorder
            // 
            this.flowReorder.Controls.Add(this.lblReorder);
            this.flowReorder.Controls.Add(this.pnlReorder);
            this.flowReorder.AutoSize = true;
            this.flowReorder.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowReorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowReorder.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowReorder.WrapContents = false;
            this.flowReorder.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowReorder.Name = "flowReorder";
            // 
            // lblReorder
            // 
            this.lblReorder.AutoSize = true;
            this.lblReorder.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblReorder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReorder.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblReorder.Text = "REORDER LEVEL *";
            this.lblReorder.UseMnemonic = false;
            this.lblReorder.Name = "lblReorder";
            // 
            // pnlReorder
            // 
            this.pnlReorder.Controls.Add(this.numReorder);
            this.pnlReorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlReorder.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReorder.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlReorder.Size = new System.Drawing.Size(310, 36);
            this.pnlReorder.Name = "pnlReorder";
            // 
            // numReorder
            // 
            this.numReorder.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numReorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numReorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numReorder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numReorder.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numReorder.ThousandsSeparator = true;
            this.numReorder.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.numReorder.Name = "numReorder";
            // 
            // flowUnitCost
            // 
            this.flowUnitCost.Controls.Add(this.lblUnitCost);
            this.flowUnitCost.Controls.Add(this.pnlUnitCost);
            this.flowUnitCost.AutoSize = true;
            this.flowUnitCost.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowUnitCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowUnitCost.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowUnitCost.WrapContents = false;
            this.flowUnitCost.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowUnitCost.Name = "flowUnitCost";
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblUnitCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblUnitCost.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblUnitCost.Text = "UNIT COST (PHP)";
            this.lblUnitCost.UseMnemonic = false;
            this.lblUnitCost.Name = "lblUnitCost";
            // 
            // pnlUnitCost
            // 
            this.pnlUnitCost.Controls.Add(this.numUnitCost);
            this.pnlUnitCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlUnitCost.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUnitCost.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlUnitCost.Size = new System.Drawing.Size(310, 36);
            this.pnlUnitCost.Name = "pnlUnitCost";
            // 
            // numUnitCost
            // 
            this.numUnitCost.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numUnitCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numUnitCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numUnitCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numUnitCost.DecimalPlaces = 2;
            this.numUnitCost.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numUnitCost.ThousandsSeparator = true;
            this.numUnitCost.Name = "numUnitCost";
            // 
            // flowBranch
            // 
            this.flowBranch.Controls.Add(this.lblBranch);
            this.flowBranch.Controls.Add(this.pnlBranch);
            this.flowBranch.AutoSize = true;
            this.flowBranch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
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
            this.lblBranch.Text = "BRANCH *";
            this.lblBranch.UseMnemonic = false;
            this.lblBranch.Name = "lblBranch";
            // 
            // pnlBranch
            // 
            this.pnlBranch.Controls.Add(this.cboBranch);
            this.pnlBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlBranch.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBranch.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlBranch.Size = new System.Drawing.Size(310, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.ItemHeight = 24;
            this.cboBranch.Name = "cboBranch";
            // 
            // flowSupplier
            // 
            this.flowSupplier.Controls.Add(this.lblSupplier);
            this.flowSupplier.Controls.Add(this.pnlSupplier);
            this.flowSupplier.AutoSize = true;
            this.flowSupplier.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowSupplier.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowSupplier.WrapContents = false;
            this.flowSupplier.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowSupplier.Name = "flowSupplier";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblSupplier.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblSupplier.Text = "SUPPLIER (OPTIONAL)";
            this.lblSupplier.UseMnemonic = false;
            this.lblSupplier.Name = "lblSupplier";
            // 
            // pnlSupplier
            // 
            this.pnlSupplier.Controls.Add(this.txtSupplier);
            this.pnlSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlSupplier.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSupplier.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlSupplier.Size = new System.Drawing.Size(310, 36);
            this.pnlSupplier.Name = "pnlSupplier";
            // 
            // txtSupplier
            // 
            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSupplier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSupplier.MaxLength = 100;
            this.txtSupplier.Name = "txtSupplier";
            // 
            // flowMenuItem
            // 
            this.flowMenuItem.Controls.Add(this.lblMenuItem);
            this.flowMenuItem.Controls.Add(this.pnlMenuItem);
            this.flowMenuItem.AutoSize = true;
            this.flowMenuItem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowMenuItem.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMenuItem.WrapContents = false;
            this.flowMenuItem.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowMenuItem.Name = "flowMenuItem";
            // 
            // lblMenuItem
            // 
            this.lblMenuItem.AutoSize = true;
            this.lblMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblMenuItem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMenuItem.Text = "LINKED MENU ITEM (OPTIONAL)";
            this.lblMenuItem.UseMnemonic = false;
            this.lblMenuItem.Name = "lblMenuItem";
            // 
            // pnlMenuItem
            // 
            this.pnlMenuItem.Controls.Add(this.cboMenuItem);
            this.pnlMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlMenuItem.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMenuItem.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlMenuItem.Size = new System.Drawing.Size(638, 38);
            this.pnlMenuItem.Name = "pnlMenuItem";
            // 
            // cboMenuItem
            // 
            this.cboMenuItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboMenuItem.ItemHeight = 24;
            this.cboMenuItem.Name = "cboMenuItem";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblNote.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblNote.Text = "Link a menu item to deduct this stock automatically when that item is sold, and to block ordering it when it runs out.";
            this.lblNote.UseMnemonic = false;
            this.lblNote.Name = "lblNote";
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
            this.btnSave.Text = "Save";
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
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
            this.lblTitle.Text = "New inventory item";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // InventoryDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(716, 600);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Create Inventory Item";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "InventoryDialog";
            this.Load += new System.EventHandler(this.InventoryDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlMenuItem.ResumeLayout(false);
            this.pnlMenuItem.PerformLayout();
            this.flowMenuItem.ResumeLayout(false);
            this.flowMenuItem.PerformLayout();
            this.pnlSupplier.ResumeLayout(false);
            this.pnlSupplier.PerformLayout();
            this.flowSupplier.ResumeLayout(false);
            this.flowSupplier.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowBranch.ResumeLayout(false);
            this.flowBranch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitCost)).EndInit();
            this.pnlUnitCost.ResumeLayout(false);
            this.pnlUnitCost.PerformLayout();
            this.flowUnitCost.ResumeLayout(false);
            this.flowUnitCost.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorder)).EndInit();
            this.pnlReorder.ResumeLayout(false);
            this.pnlReorder.PerformLayout();
            this.flowReorder.ResumeLayout(false);
            this.flowReorder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.pnlQuantity.ResumeLayout(false);
            this.pnlQuantity.PerformLayout();
            this.flowQuantity.ResumeLayout(false);
            this.flowQuantity.PerformLayout();
            this.pnlUnit.ResumeLayout(false);
            this.pnlUnit.PerformLayout();
            this.flowUnit.ResumeLayout(false);
            this.flowUnit.PerformLayout();
            this.pnlCategory.ResumeLayout(false);
            this.pnlCategory.PerformLayout();
            this.flowCategory.ResumeLayout(false);
            this.flowCategory.PerformLayout();
            this.pnlItemName.ResumeLayout(false);
            this.pnlItemName.PerformLayout();
            this.flowItemName.ResumeLayout(false);
            this.flowItemName.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.FlowLayoutPanel flowItemName;
        private System.Windows.Forms.Label lblItemName;
        private BrewHaven.WinForms.Controls.InputPanel pnlItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.FlowLayoutPanel flowCategory;
        private System.Windows.Forms.Label lblCategory;
        private BrewHaven.WinForms.Controls.InputPanel pnlCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.FlowLayoutPanel flowUnit;
        private System.Windows.Forms.Label lblUnit;
        private BrewHaven.WinForms.Controls.InputPanel pnlUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.FlowLayoutPanel flowQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private BrewHaven.WinForms.Controls.InputPanel pnlQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.FlowLayoutPanel flowReorder;
        private System.Windows.Forms.Label lblReorder;
        private BrewHaven.WinForms.Controls.InputPanel pnlReorder;
        private System.Windows.Forms.NumericUpDown numReorder;
        private System.Windows.Forms.FlowLayoutPanel flowUnitCost;
        private System.Windows.Forms.Label lblUnitCost;
        private BrewHaven.WinForms.Controls.InputPanel pnlUnitCost;
        private System.Windows.Forms.NumericUpDown numUnitCost;
        private System.Windows.Forms.FlowLayoutPanel flowBranch;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.FlowLayoutPanel flowSupplier;
        private System.Windows.Forms.Label lblSupplier;
        private BrewHaven.WinForms.Controls.InputPanel pnlSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.FlowLayoutPanel flowMenuItem;
        private System.Windows.Forms.Label lblMenuItem;
        private BrewHaven.WinForms.Controls.InputPanel pnlMenuItem;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboMenuItem;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
