#nullable disable
namespace BrewHaven.WinForms.Forms.Dashboard
{
    partial class ManagerDashboardView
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
            this.cardSales = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardOrders = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardLowStock = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardPromos = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.cardAtRisk = new BrewHaven.WinForms.Controls.Dashboard.StatCard();
            this.tlpPanels = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.pnlTrend = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.pnlTopMenu = new BrewHaven.WinForms.Controls.Dashboard.SectionPanel();
            this.chartTrend = new BrewHaven.WinForms.Controls.Dashboard.LineChartControl();
            this.tlpRoot.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.tlpPanels.SuspendLayout();
            this.pnlTrend.SuspendLayout();
            this.pnlTopMenu.SuspendLayout();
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
            this.banner.RoleName = "Manager";
            this.banner.Subtitle = "Track sales and manage operations.";
            this.banner.TabIndex = 0;
            // 
            // tlpCards
            // 
            this.tlpCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpCards.ColumnCount = 5;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0F));
            this.tlpCards.Controls.Add(this.cardSales, 0, 0);
            this.tlpCards.Controls.Add(this.cardOrders, 1, 0);
            this.tlpCards.Controls.Add(this.cardLowStock, 2, 0);
            this.tlpCards.Controls.Add(this.cardPromos, 3, 0);
            this.tlpCards.Controls.Add(this.cardAtRisk, 4, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.TabIndex = 1;
            // 
            // cardSales
            // 
            this.cardSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSales.Glyph = "₱";
            this.cardSales.GlyphIsText = true;
            this.cardSales.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardSales.Name = "cardSales";
            this.cardSales.TabIndex = 0;
            this.cardSales.Title = "Total Sales";
            this.cardSales.TrendCaption = "vs last week";
            this.cardSales.ValueText = "";
            // 
            // cardOrders
            // 
            this.cardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOrders.Glyph = "\uE7BF";
            this.cardOrders.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.TabIndex = 1;
            this.cardOrders.Title = "Total Orders";
            this.cardOrders.TrendCaption = "vs last week";
            this.cardOrders.ValueText = "";
            // 
            // cardLowStock
            // 
            this.cardLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLowStock.Glyph = "\uE7B8";
            this.cardLowStock.InverseTrend = true;
            this.cardLowStock.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.TabIndex = 2;
            this.cardLowStock.Title = "Inventory Low";
            this.cardLowStock.TrendCaption = "vs last week";
            this.cardLowStock.ValueText = "";
            // 
            // cardPromos
            // 
            this.cardPromos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPromos.Glyph = "\uE8EC";
            this.cardPromos.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.cardPromos.Name = "cardPromos";
            this.cardPromos.TabIndex = 3;
            this.cardPromos.Title = "Active Promos";
            this.cardPromos.TrendCaption = "vs last week";
            this.cardPromos.ValueText = "";
            // 
            // cardAtRisk
            // 
            this.cardAtRisk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAtRisk.Glyph = "\uE716";
            this.cardAtRisk.InverseTrend = true;
            this.cardAtRisk.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cardAtRisk.Name = "cardAtRisk";
            this.cardAtRisk.TabIndex = 4;
            this.cardAtRisk.Title = "At-Risk Customers";
            this.cardAtRisk.TrendCaption = "";
            this.cardAtRisk.ValueText = "";
            // 
            // tlpPanels
            // 
            this.tlpPanels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpPanels.ColumnCount = 2;
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpPanels.Controls.Add(this.pnlTrend, 0, 0);
            this.tlpPanels.Controls.Add(this.pnlTopMenu, 1, 0);
            this.tlpPanels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPanels.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPanels.Name = "tlpPanels";
            this.tlpPanels.RowCount = 1;
            this.tlpPanels.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPanels.TabIndex = 2;
            // 
            // pnlTrend
            // 
            this.pnlTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrend.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlTrend.MinimumSize = new System.Drawing.Size(300, 240);
            this.pnlTrend.Name = "pnlTrend";
            this.pnlTrend.ShowViewAll = false;
            this.pnlTrend.Title = "Sales Trend";
            this.pnlTrend.TabIndex = 0;
            // 
            // pnlTopMenu
            // 
            this.pnlTopMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopMenu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.pnlTopMenu.MinimumSize = new System.Drawing.Size(300, 240);
            this.pnlTopMenu.Name = "pnlTopMenu";
            this.pnlTopMenu.Title = "Top Menu";
            this.pnlTopMenu.TabIndex = 1;
            // 
            // chartTrend
            // 
            this.chartTrend.BackColor = System.Drawing.Color.White;
            this.chartTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTrend.Name = "chartTrend";
            this.chartTrend.TabIndex = 0;
            // 
            // ManagerDashboardView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(780, 560);
            this.Name = "ManagerDashboardView";
            this.Size = new System.Drawing.Size(1000, 640);
            this.pnlTopMenu.ResumeLayout(false);
            this.pnlTrend.ResumeLayout(false);
            this.tlpPanels.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpRoot;
        private BrewHaven.WinForms.Controls.Dashboard.WelcomeBanner banner;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpCards;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardSales;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardOrders;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardLowStock;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardPromos;
        private BrewHaven.WinForms.Controls.Dashboard.StatCard cardAtRisk;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpPanels;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlTrend;
        private BrewHaven.WinForms.Controls.Dashboard.SectionPanel pnlTopMenu;
        private BrewHaven.WinForms.Controls.Dashboard.LineChartControl chartTrend;
    }
}
