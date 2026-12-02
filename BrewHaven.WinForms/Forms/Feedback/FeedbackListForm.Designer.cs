#nullable disable
namespace BrewHaven.WinForms.Forms.Feedback
{
    partial class FeedbackListForm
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
            this.dgvFeedback = new System.Windows.Forms.DataGridView();
            this.colView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colManage = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colArchive = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.pnlType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlStatus = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboStatus = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategory = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboCategory = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).BeginInit();
            this.pnlSpacer.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlType.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGridCard
            // 
            this.pnlGridCard.Controls.Add(this.dgvFeedback);
            this.pnlGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGridCard.Name = "pnlGridCard";
            // 
            // dgvFeedback
            // 
            this.dgvFeedback.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colView, this.colManage, this.colArchive });
            this.dgvFeedback.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvFeedback.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFeedback.AllowUserToAddRows = false;
            this.dgvFeedback.AllowUserToDeleteRows = false;
            this.dgvFeedback.ReadOnly = true;
            this.dgvFeedback.RowHeadersVisible = false;
            this.dgvFeedback.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFeedback.MultiSelect = false;
            this.dgvFeedback.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFeedback.Name = "dgvFeedback";
            this.dgvFeedback.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvFeedback_CellClick);
            this.dgvFeedback.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvFeedback_CellDoubleClick);
            this.dgvFeedback.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvFeedback_DataBindingComplete);
            // 
            // colView
            // 
            this.colView.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colView.HeaderText = "";
            this.colView.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colView.Tag = "Secondary";
            this.colView.Text = "View";
            this.colView.UseColumnTextForButtonValue = true;
            this.colView.Width = 76;
            this.colView.Name = "colView";
            // 
            // colManage
            // 
            this.colManage.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colManage.HeaderText = "";
            this.colManage.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colManage.Tag = "Primary";
            this.colManage.Text = "Manage";
            this.colManage.UseColumnTextForButtonValue = true;
            this.colManage.Width = 90;
            this.colManage.Name = "colManage";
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
            this.flowToolbar.Controls.Add(this.lblType);
            this.flowToolbar.Controls.Add(this.pnlType);
            this.flowToolbar.Controls.Add(this.lblStatus);
            this.flowToolbar.Controls.Add(this.pnlStatus);
            this.flowToolbar.Controls.Add(this.lblCategory);
            this.flowToolbar.Controls.Add(this.pnlCategory);
            this.flowToolbar.Controls.Add(this.lblBranch);
            this.flowToolbar.Controls.Add(this.pnlBranch);
            this.flowToolbar.Controls.Add(this.lblFrom);
            this.flowToolbar.Controls.Add(this.dtpFrom);
            this.flowToolbar.Controls.Add(this.lblTo);
            this.flowToolbar.Controls.Add(this.dtpTo);
            this.flowToolbar.Controls.Add(this.lblCount);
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
            this.pnlSearch.Size = new System.Drawing.Size(220, 36);
            this.pnlSearch.Name = "pnlSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSearch.PlaceholderText = "Search subject, customer...";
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
            this.pnlType.Size = new System.Drawing.Size(120, 38);
            this.pnlType.Name = "pnlType";
            // 
            // cboType
            // 
            this.cboType.Items.AddRange(new object[] { "All types", "Feedback", "Inquiry", "Complaint" });
            this.cboType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboType.ItemHeight = 24;
            this.cboType.Name = "cboType";
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblStatus.Text = "STATUS";
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Name = "lblStatus";
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.cboStatus);
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlStatus.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlStatus.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlStatus.Size = new System.Drawing.Size(125, 38);
            this.pnlStatus.Name = "pnlStatus";
            // 
            // cboStatus
            // 
            this.cboStatus.Items.AddRange(new object[] { "All statuses", "Open", "In Progress", "Resolved", "Closed" });
            this.cboStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboStatus.ItemHeight = 24;
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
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
            this.pnlCategory.Size = new System.Drawing.Size(145, 38);
            this.pnlCategory.Name = "pnlCategory";
            // 
            // cboCategory
            // 
            this.cboCategory.Items.AddRange(new object[] { "All categories", "Service", "Product Quality", "Cleanliness", "Price", "Wait Time", "Ambiance", "Staff Behavior", "Other" });
            this.cboCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCategory.ItemHeight = 24;
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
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
            this.pnlBranch.Size = new System.Drawing.Size(170, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.ItemHeight = 24;
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblFrom.Text = "FROM";
            this.lblFrom.UseMnemonic = false;
            this.lblFrom.Name = "lblFrom";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "MMM d, yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.dtpFrom.Size = new System.Drawing.Size(150, 27);
            this.dtpFrom.ShowCheckBox = true;
            this.dtpFrom.Checked = false;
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
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.dtpTo.Size = new System.Drawing.Size(150, 27);
            this.dtpTo.ShowCheckBox = true;
            this.dtpTo.Checked = false;
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ValueChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCount.Margin = new System.Windows.Forms.Padding(4, 12, 0, 0);
            this.lblCount.Text = "";
            this.lblCount.UseMnemonic = false;
            this.lblCount.Name = "lblCount";
            // 
            // FeedbackListForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.pnlToolbar);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Customer Feedback";
            this.Name = "FeedbackListForm";
            this.Load += new System.EventHandler(this.FeedbackListForm_Load);
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.pnlCategory.ResumeLayout(false);
            this.pnlCategory.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlType.ResumeLayout(false);
            this.pnlType.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlSpacer.ResumeLayout(false);
            this.pnlSpacer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvFeedback;
        private System.Windows.Forms.DataGridViewButtonColumn colView;
        private System.Windows.Forms.DataGridViewButtonColumn colManage;
        private System.Windows.Forms.DataGridViewButtonColumn colArchive;
        private System.Windows.Forms.Panel pnlSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblSearch;
        private BrewHaven.WinForms.Controls.InputPanel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblType;
        private BrewHaven.WinForms.Controls.InputPanel pnlType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboType;
        private System.Windows.Forms.Label lblStatus;
        private BrewHaven.WinForms.Controls.InputPanel pnlStatus;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboStatus;
        private System.Windows.Forms.Label lblCategory;
        private BrewHaven.WinForms.Controls.InputPanel pnlCategory;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboCategory;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCount;
    }
}
