#nullable disable
namespace BrewHaven.WinForms.Forms.Reports
{
    partial class ReportsForm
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
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.flowSummary = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReport = new System.Windows.Forms.Label();
            this.pnlReportType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboReportType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnGenerate = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnExport = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnPrint = new BrewHaven.WinForms.Controls.RoundedButton();
            this.tabs = new BrewHaven.WinForms.Controls.Dashboard.PillTabs();
            this.pnlTabSpacer = new System.Windows.Forms.Panel();
            this.pnlReportTab = new System.Windows.Forms.Panel();
            this.pnlAnalyticsTab = new System.Windows.Forms.Panel();
            this.analyticsView = new BrewHaven.WinForms.Forms.Reports.AnalyticsView();
            this.pnlReportTab.SuspendLayout();
            this.pnlAnalyticsTab.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.pnlSpacer.SuspendLayout();
            this.flowSummary.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlReportType.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGridCard
            // 
            this.pnlGridCard.Controls.Add(this.dgvReport);
            this.pnlGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGridCard.Name = "pnlGridCard";
            // 
            // dgvReport
            // 
            this.dgvReport.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.MultiSelect = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvReport_DataBindingComplete);
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Size = new System.Drawing.Size(12, 12);
            this.pnlSpacer.Name = "pnlSpacer";
            // 
            // flowSummary
            // 
            this.flowSummary.AutoSize = true;
            this.flowSummary.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowSummary.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flowSummary.Name = "flowSummary";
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
            this.flowToolbar.Controls.Add(this.lblReport);
            this.flowToolbar.Controls.Add(this.pnlReportType);
            this.flowToolbar.Controls.Add(this.lblBranch);
            this.flowToolbar.Controls.Add(this.pnlBranch);
            this.flowToolbar.Controls.Add(this.lblFrom);
            this.flowToolbar.Controls.Add(this.dtpFrom);
            this.flowToolbar.Controls.Add(this.lblTo);
            this.flowToolbar.Controls.Add(this.dtpTo);
            this.flowToolbar.Controls.Add(this.btnGenerate);
            this.flowToolbar.Controls.Add(this.btnExport);
            this.flowToolbar.Controls.Add(this.btnPrint);
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Name = "flowToolbar";
            // 
            // lblReport
            // 
            this.lblReport.AutoSize = true;
            this.lblReport.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReport.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblReport.Text = "REPORT";
            this.lblReport.UseMnemonic = false;
            this.lblReport.Name = "lblReport";
            // 
            // pnlReportType
            // 
            this.pnlReportType.Controls.Add(this.cboReportType);
            this.pnlReportType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlReportType.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlReportType.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlReportType.Size = new System.Drawing.Size(180, 38);
            this.pnlReportType.Name = "pnlReportType";
            // 
            // cboReportType
            // 
            this.cboReportType.Items.AddRange(new object[] { "Sales", "Orders", "Customer Feedback", "Branch Summary" });
            this.cboReportType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboReportType.ItemHeight = 24;
            this.cboReportType.Name = "cboReportType";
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
            this.pnlBranch.Size = new System.Drawing.Size(180, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.ItemHeight = 24;
            this.cboBranch.Name = "cboBranch";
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
            this.dtpFrom.Size = new System.Drawing.Size(140, 27);
            this.dtpFrom.Name = "dtpFrom";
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
            this.dtpTo.Size = new System.Drawing.Size(140, 27);
            this.dtpTo.Name = "dtpTo";
            // 
            // btnGenerate
            // 
            this.btnGenerate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnGenerate.Size = new System.Drawing.Size(110, 38);
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Click += new System.EventHandler(this.BtnGenerate_Click);
            // 
            // btnExport
            // 
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(140, 38);
            this.btnExport.Text = "Export to CSV";
            this.btnExport.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnExport.Enabled = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnPrint.Size = new System.Drawing.Size(96, 38);
            this.btnPrint.Text = "Print";
            this.btnPrint.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnPrint.Enabled = false;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Click += new System.EventHandler(this.BtnPrint_Click);
            // 
            // tabs
            // 
            this.tabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabs.Size = new System.Drawing.Size(1100, 46);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.Tabs_SelectedIndexChanged);
            // 
            // pnlTabSpacer
            // 
            this.pnlTabSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlTabSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabSpacer.Size = new System.Drawing.Size(1100, 10);
            this.pnlTabSpacer.Name = "pnlTabSpacer";
            // 
            // pnlReportTab (the original report: toolbar, summary, grid)
            // 
            this.pnlReportTab.Controls.Add(this.pnlGridCard);
            this.pnlReportTab.Controls.Add(this.pnlSpacer);
            this.pnlReportTab.Controls.Add(this.flowSummary);
            this.pnlReportTab.Controls.Add(this.pnlToolbar);
            this.pnlReportTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlReportTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportTab.Name = "pnlReportTab";
            // 
            // pnlAnalyticsTab
            // 
            this.pnlAnalyticsTab.Controls.Add(this.analyticsView);
            this.pnlAnalyticsTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlAnalyticsTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAnalyticsTab.Visible = false;
            this.pnlAnalyticsTab.Name = "pnlAnalyticsTab";
            // 
            // analyticsView
            // 
            this.analyticsView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.analyticsView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.analyticsView.Name = "analyticsView";
            // 
            // ReportsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlAnalyticsTab);
            this.Controls.Add(this.pnlReportTab);
            this.Controls.Add(this.pnlTabSpacer);
            this.Controls.Add(this.tabs);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Reports";
            this.Name = "ReportsForm";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.pnlReportType.ResumeLayout(false);
            this.pnlReportType.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.flowSummary.ResumeLayout(false);
            this.flowSummary.PerformLayout();
            this.pnlSpacer.ResumeLayout(false);
            this.pnlSpacer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            this.pnlAnalyticsTab.ResumeLayout(false);
            this.pnlReportTab.ResumeLayout(false);
            this.pnlReportTab.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.FlowLayoutPanel flowSummary;
        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblReport;
        private BrewHaven.WinForms.Controls.InputPanel pnlReportType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboReportType;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private BrewHaven.WinForms.Controls.RoundedButton btnGenerate;
        private BrewHaven.WinForms.Controls.RoundedButton btnExport;
        private BrewHaven.WinForms.Controls.RoundedButton btnPrint;
        private BrewHaven.WinForms.Controls.Dashboard.PillTabs tabs;
        private System.Windows.Forms.Panel pnlTabSpacer;
        private System.Windows.Forms.Panel pnlReportTab;
        private System.Windows.Forms.Panel pnlAnalyticsTab;
        private BrewHaven.WinForms.Forms.Reports.AnalyticsView analyticsView;
    }
}
