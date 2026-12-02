#nullable disable
namespace BrewHaven.WinForms.Forms.Reports
{
    partial class SalesViewForm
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
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTopItemsCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvTopItems = new System.Windows.Forms.DataGridView();
            this.lblTopItemsTitle = new System.Windows.Forms.Label();
            this.pnlPromoCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvPromoUsage = new System.Windows.Forms.DataGridView();
            this.lblPromoTitle = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.flowTotals = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.pnlPeriod = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboPeriod = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.btnView = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnExport = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblRange = new System.Windows.Forms.Label();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.tlpBottom.SuspendLayout();
            this.pnlTopItemsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopItems)).BeginInit();
            this.pnlPromoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPromoUsage)).BeginInit();
            this.pnlSpacer.SuspendLayout();
            this.flowTotals.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlPeriod.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGridCard
            // 
            this.pnlGridCard.Controls.Add(this.dgvSales);
            this.pnlGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGridCard.Name = "pnlGridCard";
            // 
            // dgvSales
            // 
            this.dgvSales.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvSales.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.ReadOnly = true;
            this.dgvSales.RowHeadersVisible = false;
            this.dgvSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSales.MultiSelect = false;
            this.dgvSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // tlpBottom
            // 
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.Controls.Add(this.pnlTopItemsCard, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlPromoCard, 1, 0);
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBottom.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpBottom.Size = new System.Drawing.Size(1100, 250);
            this.tlpBottom.Name = "tlpBottom";
            // 
            // pnlTopItemsCard
            // 
            this.pnlTopItemsCard.Controls.Add(this.dgvTopItems);
            this.pnlTopItemsCard.Controls.Add(this.lblTopItemsTitle);
            this.pnlTopItemsCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTopItemsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopItemsCard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlTopItemsCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlTopItemsCard.Name = "pnlTopItemsCard";
            // 
            // dgvTopItems
            // 
            this.dgvTopItems.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvTopItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopItems.AllowUserToAddRows = false;
            this.dgvTopItems.AllowUserToDeleteRows = false;
            this.dgvTopItems.ReadOnly = true;
            this.dgvTopItems.RowHeadersVisible = false;
            this.dgvTopItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopItems.MultiSelect = false;
            this.dgvTopItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopItems.Name = "dgvTopItems";
            this.dgvTopItems.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // lblTopItemsTitle
            // 
            this.lblTopItemsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTopItemsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTopItemsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTopItemsTitle.Size = new System.Drawing.Size(300, 30);
            this.lblTopItemsTitle.Text = "Top selling items";
            this.lblTopItemsTitle.UseMnemonic = false;
            this.lblTopItemsTitle.Name = "lblTopItemsTitle";
            // 
            // pnlPromoCard
            // 
            this.pnlPromoCard.Controls.Add(this.dgvPromoUsage);
            this.pnlPromoCard.Controls.Add(this.lblPromoTitle);
            this.pnlPromoCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPromoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPromoCard.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlPromoCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlPromoCard.Name = "pnlPromoCard";
            // 
            // dgvPromoUsage
            // 
            this.dgvPromoUsage.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvPromoUsage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPromoUsage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPromoUsage.AllowUserToAddRows = false;
            this.dgvPromoUsage.AllowUserToDeleteRows = false;
            this.dgvPromoUsage.ReadOnly = true;
            this.dgvPromoUsage.RowHeadersVisible = false;
            this.dgvPromoUsage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPromoUsage.MultiSelect = false;
            this.dgvPromoUsage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPromoUsage.Name = "dgvPromoUsage";
            this.dgvPromoUsage.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // lblPromoTitle
            // 
            this.lblPromoTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPromoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblPromoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblPromoTitle.Size = new System.Drawing.Size(300, 30);
            this.lblPromoTitle.Text = "Promo usage";
            this.lblPromoTitle.UseMnemonic = false;
            this.lblPromoTitle.Name = "lblPromoTitle";
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Size = new System.Drawing.Size(4, 4);
            this.pnlSpacer.Name = "pnlSpacer";
            // 
            // flowTotals
            // 
            this.flowTotals.AutoSize = true;
            this.flowTotals.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTotals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowTotals.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowTotals.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flowTotals.Name = "flowTotals";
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
            this.flowToolbar.Controls.Add(this.lblPeriod);
            this.flowToolbar.Controls.Add(this.pnlPeriod);
            this.flowToolbar.Controls.Add(this.lblDate);
            this.flowToolbar.Controls.Add(this.dtpDate);
            this.flowToolbar.Controls.Add(this.lblBranch);
            this.flowToolbar.Controls.Add(this.pnlBranch);
            this.flowToolbar.Controls.Add(this.btnView);
            this.flowToolbar.Controls.Add(this.btnExport);
            this.flowToolbar.Controls.Add(this.lblRange);
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Name = "flowToolbar";
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPeriod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPeriod.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblPeriod.Text = "PERIOD";
            this.lblPeriod.UseMnemonic = false;
            this.lblPeriod.Name = "lblPeriod";
            // 
            // pnlPeriod
            // 
            this.pnlPeriod.Controls.Add(this.cboPeriod);
            this.pnlPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPeriod.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlPeriod.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlPeriod.Size = new System.Drawing.Size(130, 38);
            this.pnlPeriod.Name = "pnlPeriod";
            // 
            // cboPeriod
            // 
            this.cboPeriod.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly" });
            this.cboPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPeriod.ItemHeight = 24;
            this.cboPeriod.Name = "cboPeriod";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDate.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblDate.Text = "DATE";
            this.lblDate.UseMnemonic = false;
            this.lblDate.Name = "lblDate";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "MMM d, yyyy";
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.dtpDate.Size = new System.Drawing.Size(140, 27);
            this.dtpDate.Name = "dtpDate";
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
            // btnView
            // 
            this.btnView.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnView.Size = new System.Drawing.Size(100, 38);
            this.btnView.Text = "View";
            this.btnView.Name = "btnView";
            this.btnView.Click += new System.EventHandler(this.BtnView_Click);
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
            // lblRange
            // 
            this.lblRange.AutoSize = true;
            this.lblRange.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRange.Margin = new System.Windows.Forms.Padding(8, 12, 0, 0);
            this.lblRange.Text = "";
            this.lblRange.UseMnemonic = false;
            this.lblRange.Name = "lblRange";
            // 
            // SalesViewForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.tlpBottom);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.flowTotals);
            this.Controls.Add(this.pnlToolbar);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "View Sales";
            this.Name = "SalesViewForm";
            this.Load += new System.EventHandler(this.SalesViewForm_Load);
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.pnlPeriod.ResumeLayout(false);
            this.pnlPeriod.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.flowTotals.ResumeLayout(false);
            this.flowTotals.PerformLayout();
            this.pnlSpacer.ResumeLayout(false);
            this.pnlSpacer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPromoUsage)).EndInit();
            this.pnlPromoCard.ResumeLayout(false);
            this.pnlPromoCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopItems)).EndInit();
            this.pnlTopItemsCard.ResumeLayout(false);
            this.pnlTopItemsCard.PerformLayout();
            this.tlpBottom.ResumeLayout(false);
            this.tlpBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private BrewHaven.WinForms.Controls.CardPanel pnlTopItemsCard;
        private System.Windows.Forms.DataGridView dgvTopItems;
        private System.Windows.Forms.Label lblTopItemsTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlPromoCard;
        private System.Windows.Forms.DataGridView dgvPromoUsage;
        private System.Windows.Forms.Label lblPromoTitle;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.FlowLayoutPanel flowTotals;
        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblPeriod;
        private BrewHaven.WinForms.Controls.InputPanel pnlPeriod;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboPeriod;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private BrewHaven.WinForms.Controls.RoundedButton btnView;
        private BrewHaven.WinForms.Controls.RoundedButton btnExport;
        private System.Windows.Forms.Label lblRange;
    }
}
