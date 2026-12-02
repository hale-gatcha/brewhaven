#nullable disable
namespace BrewHaven.WinForms.Forms.Reports
{
    partial class AnalyticsView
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblGroup = new System.Windows.Forms.Label();
            this.pnlGroup = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboGroup = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.btnApply = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnExportInsights = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblRange = new System.Windows.Forms.Label();
            this.lblNotice = new System.Windows.Forms.Label();
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.tlpCharts = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.pnlTrend = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlTopItems = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlBranchHour = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlSentiment = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlComplaints = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlRetention = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.chartTrend = new BrewHaven.WinForms.Controls.Dashboard.LineChartControl();
            this.chartTopItems = new BrewHaven.WinForms.Controls.Dashboard.HorizontalBarChartControl();
            this.chartBranchHour = new BrewHaven.WinForms.Controls.Dashboard.BarChartControl();
            this.chartSentiment = new BrewHaven.WinForms.Controls.Dashboard.DonutChartControl();
            this.chartComplaints = new BrewHaven.WinForms.Controls.Dashboard.BarChartControl();
            this.chartRetention = new BrewHaven.WinForms.Controls.Dashboard.BarChartControl();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.pnlGroup.SuspendLayout();
            this.pnlScroll.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            this.pnlTrend.SuspendLayout();
            this.pnlTopItems.SuspendLayout();
            this.pnlBranchHour.SuspendLayout();
            this.pnlSentiment.SuspendLayout();
            this.pnlComplaints.SuspendLayout();
            this.pnlRetention.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.flowToolbar);
            this.pnlToolbar.AutoSize = true;
            this.pnlToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.MinimumSize = new System.Drawing.Size(0, 64);
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(12);
            this.pnlToolbar.Name = "pnlToolbar";
            // 
            // flowToolbar
            // 
            this.flowToolbar.Controls.Add(this.lblFrom);
            this.flowToolbar.Controls.Add(this.dtpFrom);
            this.flowToolbar.Controls.Add(this.lblTo);
            this.flowToolbar.Controls.Add(this.dtpTo);
            this.flowToolbar.Controls.Add(this.lblBranch);
            this.flowToolbar.Controls.Add(this.pnlBranch);
            this.flowToolbar.Controls.Add(this.lblGroup);
            this.flowToolbar.Controls.Add(this.pnlGroup);
            this.flowToolbar.Controls.Add(this.btnApply);
            this.flowToolbar.Controls.Add(this.btnExportInsights);
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Name = "flowToolbar";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblFrom.Text = "DATE FROM";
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
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblTo.Text = "DATE TO";
            this.lblTo.UseMnemonic = false;
            this.lblTo.Name = "lblTo";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "MMM d, yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 6, 16, 0);
            this.dtpTo.Size = new System.Drawing.Size(140, 27);
            this.dtpTo.Name = "dtpTo";
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblBranch.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblBranch.Text = "BRANCH";
            this.lblBranch.UseMnemonic = false;
            this.lblBranch.Name = "lblBranch";
            // 
            // pnlBranch
            // 
            this.pnlBranch.Controls.Add(this.cboBranch);
            this.pnlBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlBranch.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlBranch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlBranch.Size = new System.Drawing.Size(180, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.Name = "cboBranch";
            // 
            // lblGroup
            // 
            this.lblGroup.AutoSize = true;
            this.lblGroup.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblGroup.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblGroup.Text = "SALES TREND BY";
            this.lblGroup.UseMnemonic = false;
            this.lblGroup.Name = "lblGroup";
            // 
            // pnlGroup
            // 
            this.pnlGroup.Controls.Add(this.cboGroup);
            this.pnlGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGroup.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlGroup.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlGroup.Size = new System.Drawing.Size(120, 38);
            this.pnlGroup.Name = "pnlGroup";
            // 
            // cboGroup
            // 
            this.cboGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboGroup.SelectedIndexChanged += new System.EventHandler(this.CboGroup_SelectedIndexChanged);
            this.cboGroup.Name = "cboGroup";
            // 
            // btnApply
            // 
            this.btnApply.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnApply.Size = new System.Drawing.Size(100, 38);
            this.btnApply.Text = "Apply";
            this.btnApply.Click += new System.EventHandler(this.BtnApply_Click);
            this.btnApply.Name = "btnApply";
            // 
            // btnExportInsights
            // 
            this.btnExportInsights.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExportInsights.Size = new System.Drawing.Size(200, 38);
            this.btnExportInsights.Text = "Export Insights to CSV";
            this.btnExportInsights.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnExportInsights.Click += new System.EventHandler(this.BtnExportInsights_Click);
            this.btnExportInsights.Name = "btnExportInsights";
            // 
            // lblRange
            // 
            this.lblRange.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRange.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRange.Padding = new System.Windows.Forms.Padding(2, 8, 0, 0);
            this.lblRange.Size = new System.Drawing.Size(900, 32);
            this.lblRange.Text = "Hover a bar, point or slice for exact values; click it to see the records behind it.";
            this.lblRange.UseMnemonic = false;
            this.lblRange.Name = "lblRange";
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(58)))), ((int)(((byte)(36)))));
            this.lblNotice.Text = "";
            this.lblNotice.UseMnemonic = false;
            this.lblNotice.Name = "lblNotice";
            // 
            // pnlScroll
            // 
            this.pnlScroll.Controls.Add(this.tlpCharts);
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Padding = new System.Windows.Forms.Padding(0, 4, 6, 0);
            this.pnlScroll.Name = "pnlScroll";
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.Controls.Add(this.pnlTrend, 0, 0);
            this.tlpCharts.Controls.Add(this.pnlTopItems, 1, 0);
            this.tlpCharts.Controls.Add(this.pnlBranchHour, 0, 1);
            this.tlpCharts.Controls.Add(this.pnlSentiment, 1, 1);
            this.tlpCharts.Controls.Add(this.pnlComplaints, 0, 2);
            this.tlpCharts.Controls.Add(this.pnlRetention, 1, 2);
            this.tlpCharts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpCharts.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCharts.RowCount = 3;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 390F));
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 390F));
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 390F));
            this.tlpCharts.Size = new System.Drawing.Size(900, 1170);
            this.tlpCharts.Name = "tlpCharts";
            // 
            // pnlTrend
            // 
            this.pnlTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrend.LinkText = "Export PNG \u2193";
            this.pnlTrend.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlTrend.MinimumSize = new System.Drawing.Size(320, 300);
            this.pnlTrend.Title = "Sales Trend";
            this.pnlTrend.Name = "pnlTrend";
            // 
            // pnlTopItems
            // 
            this.pnlTopItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopItems.LinkText = "Export PNG \u2193";
            this.pnlTopItems.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlTopItems.MinimumSize = new System.Drawing.Size(320, 300);
            this.pnlTopItems.Title = "Top-Selling Menu Items (top 10)";
            this.pnlTopItems.Name = "pnlTopItems";
            // 
            // pnlBranchHour
            // 
            this.pnlBranchHour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBranchHour.LinkText = "Export PNG \u2193";
            this.pnlBranchHour.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlBranchHour.MinimumSize = new System.Drawing.Size(320, 300);
            this.pnlBranchHour.Title = "Sales by Branch";
            this.pnlBranchHour.Name = "pnlBranchHour";
            // 
            // pnlSentiment
            // 
            this.pnlSentiment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSentiment.LinkText = "Export PNG \u2193";
            this.pnlSentiment.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlSentiment.MinimumSize = new System.Drawing.Size(320, 300);
            this.pnlSentiment.Title = "Feedback Sentiment";
            this.pnlSentiment.Name = "pnlSentiment";
            // 
            // pnlComplaints
            // 
            this.pnlComplaints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlComplaints.LinkText = "Export PNG \u2193";
            this.pnlComplaints.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.pnlComplaints.MinimumSize = new System.Drawing.Size(320, 300);
            this.pnlComplaints.Title = "Complaints per Category";
            this.pnlComplaints.Name = "pnlComplaints";
            // 
            // pnlRetention
            // 
            this.pnlRetention.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRetention.LinkText = "Export PNG \u2193";
            this.pnlRetention.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlRetention.MinimumSize = new System.Drawing.Size(320, 300);
            this.pnlRetention.Title = "Customer Retention";
            this.pnlRetention.Name = "pnlRetention";
            // 
            // chartTrend
            // 
            this.chartTrend.BackColor = System.Drawing.Color.White;
            this.chartTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTrend.Name = "chartTrend";
            // 
            // chartTopItems
            // 
            this.chartTopItems.BackColor = System.Drawing.Color.White;
            this.chartTopItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTopItems.Name = "chartTopItems";
            // 
            // chartBranchHour
            // 
            this.chartBranchHour.BackColor = System.Drawing.Color.White;
            this.chartBranchHour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartBranchHour.Name = "chartBranchHour";
            // 
            // chartSentiment
            // 
            this.chartSentiment.BackColor = System.Drawing.Color.White;
            this.chartSentiment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSentiment.Name = "chartSentiment";
            // 
            // chartComplaints
            // 
            this.chartComplaints.BackColor = System.Drawing.Color.White;
            this.chartComplaints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartComplaints.Name = "chartComplaints";
            // 
            // chartRetention
            // 
            this.chartRetention.BackColor = System.Drawing.Color.White;
            this.chartRetention.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartRetention.Stacked = true;
            this.chartRetention.Name = "chartRetention";
            // 
            // AnalyticsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.Controls.Add(this.pnlScroll);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.lblRange);
            this.Controls.Add(this.pnlToolbar);
            this.Size = new System.Drawing.Size(1000, 640);
            this.Name = "AnalyticsView";
            this.pnlRetention.ResumeLayout(false);
            this.pnlRetention.PerformLayout();
            this.pnlComplaints.ResumeLayout(false);
            this.pnlComplaints.PerformLayout();
            this.pnlSentiment.ResumeLayout(false);
            this.pnlSentiment.PerformLayout();
            this.pnlBranchHour.ResumeLayout(false);
            this.pnlBranchHour.PerformLayout();
            this.pnlTopItems.ResumeLayout(false);
            this.pnlTopItems.PerformLayout();
            this.pnlTrend.ResumeLayout(false);
            this.pnlTrend.PerformLayout();
            this.tlpCharts.ResumeLayout(false);
            this.tlpCharts.PerformLayout();
            this.pnlScroll.ResumeLayout(false);
            this.pnlScroll.PerformLayout();
            this.pnlGroup.ResumeLayout(false);
            this.pnlGroup.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.Label lblGroup;
        private BrewHaven.WinForms.Controls.InputPanel pnlGroup;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboGroup;
        private BrewHaven.WinForms.Controls.RoundedButton btnApply;
        private BrewHaven.WinForms.Controls.RoundedButton btnExportInsights;
        private System.Windows.Forms.Label lblRange;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.Panel pnlScroll;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpCharts;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlTrend;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlTopItems;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlBranchHour;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlSentiment;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlComplaints;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlRetention;
        private BrewHaven.WinForms.Controls.Dashboard.LineChartControl chartTrend;
        private BrewHaven.WinForms.Controls.Dashboard.HorizontalBarChartControl chartTopItems;
        private BrewHaven.WinForms.Controls.Dashboard.BarChartControl chartBranchHour;
        private BrewHaven.WinForms.Controls.Dashboard.DonutChartControl chartSentiment;
        private BrewHaven.WinForms.Controls.Dashboard.BarChartControl chartComplaints;
        private BrewHaven.WinForms.Controls.Dashboard.BarChartControl chartRetention;
    }
}
