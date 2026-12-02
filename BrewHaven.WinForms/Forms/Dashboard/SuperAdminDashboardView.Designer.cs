#nullable disable
namespace BrewHaven.WinForms.Forms.Dashboard
{
    partial class SuperAdminDashboardView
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
            this.cardUsers = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardBranches = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardSales = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardFeedback = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.tlpPanels = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.pnlSales = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlActivities = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.chartSales = new BrewHaven.WinForms.Controls.Dashboard.BarChartControl();
            this.tlpRoot.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.tlpPanels.SuspendLayout();
            this.pnlSales.SuspendLayout();
            this.pnlActivities.SuspendLayout();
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
            this.banner.RoleName = "Super Admin";
            this.banner.Subtitle = "Here's the overall system overview.";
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
            this.tlpCards.Controls.Add(this.cardUsers, 0, 0);
            this.tlpCards.Controls.Add(this.cardBranches, 1, 0);
            this.tlpCards.Controls.Add(this.cardSales, 2, 0);
            this.tlpCards.Controls.Add(this.cardFeedback, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.TabIndex = 1;
            // 
            // cardUsers
            // 
            this.cardUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardUsers.Glyph = "\uE716";
            this.cardUsers.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardUsers.Name = "cardUsers";
            this.cardUsers.TabIndex = 0;
            this.cardUsers.Title = "Total Users";
            this.cardUsers.TrendCaption = "vs last month";
            this.cardUsers.ValueText = "";
            // 
            // cardBranches
            // 
            this.cardBranches.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBranches.Glyph = "\uE707";
            this.cardBranches.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardBranches.Name = "cardBranches";
            this.cardBranches.TabIndex = 1;
            this.cardBranches.Title = "Branches";
            this.cardBranches.TrendCaption = "vs last month";
            this.cardBranches.ValueText = "";
            // 
            // cardSales
            // 
            this.cardSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSales.Glyph = "₱";
            this.cardSales.GlyphIsText = true;
            this.cardSales.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardSales.Name = "cardSales";
            this.cardSales.TabIndex = 2;
            this.cardSales.Title = "Total Sales";
            this.cardSales.TrendCaption = "vs last month";
            this.cardSales.ValueText = "";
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
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpPanels.Controls.Add(this.pnlSales, 0, 0);
            this.tlpPanels.Controls.Add(this.pnlActivities, 1, 0);
            this.tlpPanels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPanels.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPanels.Name = "tlpPanels";
            this.tlpPanels.RowCount = 1;
            this.tlpPanels.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPanels.TabIndex = 2;
            // 
            // pnlSales
            // 
            this.pnlSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSales.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlSales.MinimumSize = new System.Drawing.Size(300, 240);
            this.pnlSales.Name = "pnlSales";
            this.pnlSales.ShowViewAll = false;
            this.pnlSales.Title = "Sales Overview";
            this.pnlSales.TabIndex = 0;
            // 
            // pnlActivities
            // 
            this.pnlActivities.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActivities.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlActivities.MinimumSize = new System.Drawing.Size(300, 240);
            this.pnlActivities.Name = "pnlActivities";
            this.pnlActivities.Title = "Recent Activities";
            this.pnlActivities.TabIndex = 1;
            // 
            // chartSales
            // 
            this.chartSales.BackColor = System.Drawing.Color.White;
            this.chartSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSales.Name = "chartSales";
            this.chartSales.TabIndex = 0;
            // 
            // SuperAdminDashboardView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(780, 560);
            this.Name = "SuperAdminDashboardView";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlActivities.ResumeLayout(false);
            this.pnlSales.ResumeLayout(false);
            this.tlpPanels.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpRoot;
        private BrewHaven.WinForms.Controls.Dashboard.WelcomeBanner banner;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpCards;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardUsers;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardBranches;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardSales;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardFeedback;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpPanels;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlSales;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlActivities;
        private BrewHaven.WinForms.Controls.Dashboard.BarChartControl chartSales;
    }
}
