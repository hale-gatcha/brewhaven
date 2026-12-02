#nullable disable
namespace BrewHaven.WinForms.Forms.Archive
{
    partial class ArchivePage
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
            this.components = new System.ComponentModel.Container();
            this.pnlGridCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvArchive = new System.Windows.Forms.DataGridView();
            this.colRestore = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlSpacerBottom = new System.Windows.Forms.Panel();
            this.flowSummary = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWarnings = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.pnlType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblTenant = new System.Windows.Forms.Label();
            this.pnlTenant = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboTenant = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnRefresh = new BrewHaven.WinForms.Controls.RoundedButton();
            this.tip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchive)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlType.SuspendLayout();
            this.pnlTenant.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlGridCard
            //
            this.pnlGridCard.Controls.Add(this.dgvArchive);
            this.pnlGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGridCard.Name = "pnlGridCard";
            //
            // dgvArchive
            //
            this.dgvArchive.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colRestore });
            this.dgvArchive.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvArchive.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvArchive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvArchive.AllowUserToAddRows = false;
            this.dgvArchive.AllowUserToDeleteRows = false;
            this.dgvArchive.ReadOnly = true;
            this.dgvArchive.RowHeadersVisible = false;
            this.dgvArchive.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArchive.MultiSelect = false;
            this.dgvArchive.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArchive.Name = "dgvArchive";
            this.dgvArchive.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvArchive_CellClick);
            this.dgvArchive.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvArchive_CellDoubleClick);
            this.dgvArchive.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvArchive_DataBindingComplete);
            //
            // colRestore
            //
            this.colRestore.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colRestore.HeaderText = "";
            this.colRestore.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colRestore.Tag = "Primary";
            this.colRestore.Text = "Restore";
            this.colRestore.UseColumnTextForButtonValue = true;
            this.colRestore.Width = 96;
            this.colRestore.Name = "colRestore";
            //
            // pnlSpacerBottom
            //
            this.pnlSpacerBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacerBottom.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacerBottom.Size = new System.Drawing.Size(16, 6);
            this.pnlSpacerBottom.Name = "pnlSpacerBottom";
            //
            // flowSummary
            //
            this.flowSummary.AutoSize = true;
            this.flowSummary.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowSummary.MinimumSize = new System.Drawing.Size(0, 36);
            this.flowSummary.Padding = new System.Windows.Forms.Padding(0);
            this.flowSummary.Name = "flowSummary";
            //
            // lblWarnings
            //
            this.lblWarnings.AutoSize = true;
            this.lblWarnings.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWarnings.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblWarnings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(58)))), ((int)(((byte)(36)))));
            this.lblWarnings.MaximumSize = new System.Drawing.Size(1100, 0);
            this.lblWarnings.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblWarnings.Text = "";
            this.lblWarnings.UseMnemonic = false;
            this.lblWarnings.Visible = false;
            this.lblWarnings.Name = "lblWarnings";
            //
            // pnlSpacer
            //
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Size = new System.Drawing.Size(16, 12);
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
            this.flowToolbar.Controls.Add(this.lblType);
            this.flowToolbar.Controls.Add(this.pnlType);
            this.flowToolbar.Controls.Add(this.lblTenant);
            this.flowToolbar.Controls.Add(this.pnlTenant);
            this.flowToolbar.Controls.Add(this.lblFrom);
            this.flowToolbar.Controls.Add(this.dtpFrom);
            this.flowToolbar.Controls.Add(this.lblTo);
            this.flowToolbar.Controls.Add(this.dtpTo);
            this.flowToolbar.Controls.Add(this.btnRefresh);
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
            this.txtSearch.PlaceholderText = "Search name, branch, reason...";
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
            //
            // lblType
            //
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblType.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblType.Text = "TYPE";
            this.lblType.UseMnemonic = false;
            this.lblType.Name = "lblType";
            //
            // pnlType
            //
            this.pnlType.Controls.Add(this.cboType);
            this.pnlType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlType.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlType.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlType.Size = new System.Drawing.Size(140, 38);
            this.pnlType.Name = "pnlType";
            //
            // cboType
            //
            this.cboType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboType.ItemHeight = 24;
            this.cboType.Name = "cboType";
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            //
            // lblTenant
            //
            this.lblTenant.AutoSize = true;
            this.lblTenant.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTenant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTenant.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblTenant.Text = "TENANT";
            this.lblTenant.UseMnemonic = false;
            this.lblTenant.Name = "lblTenant";
            //
            // pnlTenant
            //
            this.pnlTenant.Controls.Add(this.cboTenant);
            this.pnlTenant.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTenant.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlTenant.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlTenant.Size = new System.Drawing.Size(150, 38);
            this.pnlTenant.Name = "pnlTenant";
            //
            // cboTenant
            //
            this.cboTenant.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTenant.ItemHeight = 24;
            this.cboTenant.Name = "cboTenant";
            this.cboTenant.SelectedIndexChanged += new System.EventHandler(this.CboTenant_SelectedIndexChanged);
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblFrom.Text = "ARCHIVED FROM";
            this.lblFrom.UseMnemonic = false;
            this.lblFrom.Name = "lblFrom";
            //
            // dtpFrom
            //
            this.dtpFrom.CustomFormat = "MMM d, yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.dtpFrom.ShowCheckBox = true;
            this.dtpFrom.Size = new System.Drawing.Size(150, 27);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.ValueChanged += new System.EventHandler(this.Filter_Changed);
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblTo.Text = "TO";
            this.lblTo.UseMnemonic = false;
            this.lblTo.Name = "lblTo";
            //
            // dtpTo
            //
            this.dtpTo.CustomFormat = "MMM d, yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 6, 16, 0);
            this.dtpTo.ShowCheckBox = true;
            this.dtpTo.Size = new System.Drawing.Size(150, 27);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ValueChanged += new System.EventHandler(this.Filter_Changed);
            //
            // btnRefresh
            //
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(110, 38);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            //
            // ArchivePage
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlSpacerBottom);
            this.Controls.Add(this.flowSummary);
            this.Controls.Add(this.lblWarnings);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.pnlToolbar);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Archive";
            this.Name = "ArchivePage";
            this.Load += new System.EventHandler(this.ArchivePage_Load);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlType.ResumeLayout(false);
            this.pnlTenant.ResumeLayout(false);
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchive)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvArchive;
        private System.Windows.Forms.DataGridViewButtonColumn colRestore;
        private System.Windows.Forms.Panel pnlSpacerBottom;
        private System.Windows.Forms.FlowLayoutPanel flowSummary;
        private System.Windows.Forms.Label lblWarnings;
        private System.Windows.Forms.Panel pnlSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblSearch;
        private BrewHaven.WinForms.Controls.InputPanel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblType;
        private BrewHaven.WinForms.Controls.InputPanel pnlType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboType;
        private System.Windows.Forms.Label lblTenant;
        private BrewHaven.WinForms.Controls.InputPanel pnlTenant;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboTenant;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private BrewHaven.WinForms.Controls.RoundedButton btnRefresh;
        private System.Windows.Forms.ToolTip tip;
    }
}
