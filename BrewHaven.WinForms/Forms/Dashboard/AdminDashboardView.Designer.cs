#nullable disable
namespace BrewHaven.WinForms.Forms.Dashboard
{
    partial class AdminDashboardView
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
            this.tlpRoot = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.banner = new BrewHaven.WinForms.Controls.Dashboard.WelcomeBanner();
            this.tlpCards = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.cardCustomers = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardComplaints = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardInquiries = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardFeedback = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.tlpPanels = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.pnlFeedback = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlComplaints = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.chartFeedback = new BrewHaven.WinForms.Controls.Dashboard.DonutChartControl();
            this.tlpRoot.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.tlpPanels.SuspendLayout();
            this.pnlFeedback.SuspendLayout();
            this.pnlComplaints.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.banner, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpCards, 0, 1);
            this.tlpRoot.Controls.Add(this.tlpPanels, 0, 2);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 144F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1000, 640);
            this.tlpRoot.TabIndex = 0;
            // 
            // banner
            // 
            this.banner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.banner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.banner.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.banner.Name = "banner";
            this.banner.RoleName = "Admin";
            this.banner.Subtitle = "Manage customer concerns and feedback.";
            this.banner.TabIndex = 0;
            // 
            // tlpCards
            // 
            this.tlpCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpCards.ColumnCount = 4;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0F));
            this.tlpCards.Controls.Add(this.cardCustomers, 0, 0);
            this.tlpCards.Controls.Add(this.cardComplaints, 1, 0);
            this.tlpCards.Controls.Add(this.cardInquiries, 2, 0);
            this.tlpCards.Controls.Add(this.cardFeedback, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.TabIndex = 1;
            // 
            // cardCustomers
            // 
            this.cardCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCustomers.Glyph = "\uE77B";
            this.cardCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardCustomers.Name = "cardCustomers";
            this.cardCustomers.TabIndex = 0;
            this.cardCustomers.Title = "Total Customers";
            this.cardCustomers.TrendCaption = "vs last month";
            this.cardCustomers.ValueText = "";
            // 
            // cardComplaints
            // 
            this.cardComplaints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardComplaints.Glyph = "\uE7BA";
            this.cardComplaints.InverseTrend = true;
            this.cardComplaints.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardComplaints.Name = "cardComplaints";
            this.cardComplaints.TabIndex = 1;
            this.cardComplaints.Title = "Complaints";
            this.cardComplaints.TrendCaption = "vs last month";
            this.cardComplaints.ValueText = "";
            // 
            // cardInquiries
            // 
            this.cardInquiries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardInquiries.Glyph = "\uE897";
            this.cardInquiries.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardInquiries.Name = "cardInquiries";
            this.cardInquiries.TabIndex = 2;
            this.cardInquiries.Title = "Inquiries";
            this.cardInquiries.TrendCaption = "vs last month";
            this.cardInquiries.ValueText = "";
            // 
            // cardFeedback
            // 
            this.cardFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardFeedback.Glyph = "\uE8F2";
            this.cardFeedback.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cardFeedback.Name = "cardFeedback";
            this.cardFeedback.TabIndex = 3;
            this.cardFeedback.Title = "Feedback";
            this.cardFeedback.TrendCaption = "vs last month";
            this.cardFeedback.ValueText = "";
            // 
            // tlpPanels
            // 
            this.tlpPanels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpPanels.ColumnCount = 2;
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpPanels.Controls.Add(this.pnlFeedback, 0, 0);
            this.tlpPanels.Controls.Add(this.pnlComplaints, 1, 0);
            this.tlpPanels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPanels.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPanels.Name = "tlpPanels";
            this.tlpPanels.RowCount = 1;
            this.tlpPanels.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPanels.TabIndex = 2;
            // 
            // pnlFeedback
            // 
            this.pnlFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFeedback.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlFeedback.MinimumSize = new System.Drawing.Size(300, 240);
            this.pnlFeedback.Name = "pnlFeedback";
            this.pnlFeedback.ShowViewAll = false;
            this.pnlFeedback.Title = "Customer Feedback";
            this.pnlFeedback.TabIndex = 0;
            // 
            // pnlComplaints
            // 
            this.pnlComplaints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlComplaints.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlComplaints.MinimumSize = new System.Drawing.Size(300, 240);
            this.pnlComplaints.Name = "pnlComplaints";
            this.pnlComplaints.Title = "Recent Complaints";
            this.pnlComplaints.TabIndex = 1;
            // 
            // chartFeedback
            // 
            this.chartFeedback.BackColor = System.Drawing.Color.White;
            this.chartFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartFeedback.Name = "chartFeedback";
            this.chartFeedback.TabIndex = 0;
            // 
            // AdminDashboardView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(780, 560);
            this.Name = "AdminDashboardView";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlComplaints.ResumeLayout(false);
            this.pnlFeedback.ResumeLayout(false);
            this.tlpPanels.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpRoot;
        private BrewHaven.WinForms.Controls.Dashboard.WelcomeBanner banner;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpCards;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardCustomers;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardComplaints;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardInquiries;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardFeedback;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpPanels;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlFeedback;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlComplaints;
        private BrewHaven.WinForms.Controls.Dashboard.DonutChartControl chartFeedback;
    }
}
