#nullable disable
namespace BrewHaven.WinForms.Forms.Inventory
{
    partial class InventoryListForm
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
            this.pnlGridCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.colStockIn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colStockOut = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colArchive = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategory = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboCategory = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.chkLowStock = new System.Windows.Forms.CheckBox();
            this.btnCreate = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.pnlSpacer.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGridCard
            // 
            this.pnlGridCard.Controls.Add(this.dgvInventory);
            this.pnlGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGridCard.Name = "pnlGridCard";
            // 
            // dgvInventory
            // 
            this.dgvInventory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colStockIn, this.colStockOut, this.colEdit, this.colArchive });
            this.dgvInventory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvInventory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.AllowUserToDeleteRows = false;
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.RowHeadersVisible = false;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.MultiSelect = false;
            this.dgvInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvInventory_CellClick);
            this.dgvInventory.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvInventory_CellDoubleClick);
            this.dgvInventory.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvInventory_DataBindingComplete);
            // 
            // colStockIn
            // 
            this.colStockIn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colStockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colStockIn.HeaderText = "";
            this.colStockIn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colStockIn.Tag = "Secondary";
            this.colStockIn.Text = "Stock In";
            this.colStockIn.UseColumnTextForButtonValue = true;
            this.colStockIn.Width = 92;
            this.colStockIn.Name = "colStockIn";
            // 
            // colStockOut
            // 
            this.colStockOut.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colStockOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colStockOut.HeaderText = "";
            this.colStockOut.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colStockOut.Tag = "Secondary";
            this.colStockOut.Text = "Stock Out";
            this.colStockOut.UseColumnTextForButtonValue = true;
            this.colStockOut.Width = 98;
            this.colStockOut.Name = "colStockOut";
            // 
            // colEdit
            // 
            this.colEdit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colEdit.HeaderText = "";
            this.colEdit.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colEdit.Tag = "Primary";
            this.colEdit.Text = "Edit";
            this.colEdit.UseColumnTextForButtonValue = true;
            this.colEdit.Width = 72;
            this.colEdit.Name = "colEdit";
            // 
            // colArchive
            // 
            this.colArchive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colArchive.HeaderText = "";
            this.colArchive.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colArchive.Tag = "Danger";
            this.colArchive.Text = "Archive";
            this.colArchive.UseColumnTextForButtonValue = true;
            this.colArchive.Width = 92;
            this.colArchive.Name = "colArchive";
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Size = new System.Drawing.Size(16, 16);
            this.pnlSpacer.Name = "pnlSpacer";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.flowToolbar);
            this.pnlToolbar.AutoSize = true;
            this.pnlToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(12);
            this.pnlToolbar.MinimumSize = new System.Drawing.Size(0, 64);
            this.pnlToolbar.Name = "pnlToolbar";
            // 
            // flowToolbar
            // 
            this.flowToolbar.Controls.Add(this.lblSearch);
            this.flowToolbar.Controls.Add(this.pnlSearch);
            this.flowToolbar.Controls.Add(this.lblCategory);
            this.flowToolbar.Controls.Add(this.pnlCategory);
            this.flowToolbar.Controls.Add(this.lblBranch);
            this.flowToolbar.Controls.Add(this.pnlBranch);
            this.flowToolbar.Controls.Add(this.chkLowStock);
            this.flowToolbar.Controls.Add(this.btnCreate);
            this.flowToolbar.Controls.Add(this.lblLowStock);
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Name = "flowToolbar";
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
            this.pnlSearch.Size = new System.Drawing.Size(230, 36);
            this.pnlSearch.Name = "pnlSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSearch.PlaceholderText = "Search item, supplier...";
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.Filters_Changed);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblCategory.Text = "CATEGORY";
            this.lblCategory.UseMnemonic = false;
            this.lblCategory.Name = "lblCategory";
            // 
            // pnlCategory
            // 
            this.pnlCategory.Controls.Add(this.cboCategory);
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCategory.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlCategory.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlCategory.Size = new System.Drawing.Size(160, 38);
            this.pnlCategory.Name = "pnlCategory";
            // 
            // cboCategory
            // 
            this.cboCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCategory.ItemHeight = 24;
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.Filters_Changed);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblBranch.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblBranch.Text = "BRANCH";
            this.lblBranch.UseMnemonic = false;
            this.lblBranch.Name = "lblBranch";
            // 
            // pnlBranch
            // 
            this.pnlBranch.Controls.Add(this.cboBranch);
            this.pnlBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlBranch.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlBranch.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlBranch.Size = new System.Drawing.Size(160, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.ItemHeight = 24;
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.SelectedIndexChanged += new System.EventHandler(this.Filters_Changed);
            // 
            // chkLowStock
            // 
            this.chkLowStock.AutoSize = true;
            this.chkLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.chkLowStock.Margin = new System.Windows.Forms.Padding(0, 10, 14, 0);
            this.chkLowStock.Text = "Low stock only";
            this.chkLowStock.Name = "chkLowStock";
            this.chkLowStock.CheckedChanged += new System.EventHandler(this.Filters_Changed);
            // 
            // btnCreate
            // 
            this.btnCreate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCreate.Size = new System.Drawing.Size(120, 38);
            this.btnCreate.Text = "+  Create";
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);
            // 
            // lblLowStock
            // 
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(125)))), ((int)(((byte)(90)))));
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblLowStock.Margin = new System.Windows.Forms.Padding(8, 5, 0, 0);
            this.lblLowStock.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.lblLowStock.Text = "No low-stock items";
            this.lblLowStock.UseMnemonic = false;
            this.lblLowStock.Name = "lblLowStock";
            // 
            // InventoryListForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.pnlToolbar);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Inventory";
            this.Name = "InventoryListForm";
            this.Load += new System.EventHandler(this.InventoryListForm_Load);
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.pnlCategory.ResumeLayout(false);
            this.pnlCategory.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlSpacer.ResumeLayout(false);
            this.pnlSpacer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.DataGridViewButtonColumn colStockIn;
        private System.Windows.Forms.DataGridViewButtonColumn colStockOut;
        private System.Windows.Forms.DataGridViewButtonColumn colEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colArchive;
        private System.Windows.Forms.Panel pnlSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblSearch;
        private BrewHaven.WinForms.Controls.InputPanel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCategory;
        private BrewHaven.WinForms.Controls.InputPanel pnlCategory;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboCategory;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.CheckBox chkLowStock;
        private BrewHaven.WinForms.Controls.RoundedButton btnCreate;
        private System.Windows.Forms.Label lblLowStock;
    }
}
