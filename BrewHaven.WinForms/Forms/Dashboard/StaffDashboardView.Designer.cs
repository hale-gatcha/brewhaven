#nullable disable
namespace BrewHaven.WinForms.Forms.Dashboard
{
    partial class StaffDashboardView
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
            this.cardOrders = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardSales = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardCustomers = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.tlpPanels = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.pnlOrders = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.cheerCard = new BrewHaven.WinForms.Controls.Dashboard.CheerCard();
            this.tlpRoot.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.tlpPanels.SuspendLayout();
            this.pnlOrders.SuspendLayout();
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
            this.banner.RoleName = "Staff";
            this.banner.Subtitle = "Serve with a smile!";
            this.banner.TabIndex = 0;
            // 
            // tlpCards
            // 
            this.tlpCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpCards.ColumnCount = 3;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpCards.Controls.Add(this.cardOrders, 0, 0);
            this.tlpCards.Controls.Add(this.cardSales, 1, 0);
            this.tlpCards.Controls.Add(this.cardCustomers, 2, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.TabIndex = 1;
            // 
            // cardOrders
            // 
            this.cardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOrders.Glyph = "\uE7BF";
            this.cardOrders.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.TabIndex = 0;
            this.cardOrders.Title = "Today's Orders";
            this.cardOrders.TrendCaption = "vs yesterday";
            this.cardOrders.ValueText = "";
            // 
            // cardSales
            // 
            this.cardSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSales.Glyph = "₱";
            this.cardSales.GlyphIsText = true;
            this.cardSales.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardSales.Name = "cardSales";
            this.cardSales.TabIndex = 1;
            this.cardSales.Title = "Total Sales";
            this.cardSales.TrendCaption = "vs yesterday";
            this.cardSales.ValueText = "";
            // 
            // cardCustomers
            // 
            this.cardCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCustomers.Glyph = "\uE8FA";
            this.cardCustomers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cardCustomers.Name = "cardCustomers";
            this.cardCustomers.TabIndex = 2;
            this.cardCustomers.Title = "Customers Registered Today";
            this.cardCustomers.TrendCaption = "vs yesterday";
            this.cardCustomers.ValueText = "";
            // 
            // tlpPanels
            // 
            this.tlpPanels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpPanels.ColumnCount = 2;
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpPanels.Controls.Add(this.pnlOrders, 0, 0);
            this.tlpPanels.Controls.Add(this.cheerCard, 1, 0);
            this.tlpPanels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPanels.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPanels.Name = "tlpPanels";
            this.tlpPanels.RowCount = 1;
            this.tlpPanels.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPanels.TabIndex = 2;
            // 
            // pnlOrders
            // 
            this.pnlOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrders.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlOrders.MinimumSize = new System.Drawing.Size(300, 240);
            this.pnlOrders.Name = "pnlOrders";
            this.pnlOrders.ShowViewAll = false;
            this.pnlOrders.Title = "Recent Orders";
            this.pnlOrders.TabIndex = 0;
            // 
            // cheerCard
            // 
            this.cheerCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cheerCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.cheerCard.MinimumSize = new System.Drawing.Size(300, 240);
            this.cheerCard.Name = "cheerCard";
            this.cheerCard.TabIndex = 1;
            // 
            // StaffDashboardView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(780, 560);
            this.Name = "StaffDashboardView";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlOrders.ResumeLayout(false);
            this.tlpPanels.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpRoot;
        private BrewHaven.WinForms.Controls.Dashboard.WelcomeBanner banner;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpCards;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardOrders;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardSales;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardCustomers;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpPanels;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlOrders;
        private BrewHaven.WinForms.Controls.Dashboard.CheerCard cheerCard;
    }
}
