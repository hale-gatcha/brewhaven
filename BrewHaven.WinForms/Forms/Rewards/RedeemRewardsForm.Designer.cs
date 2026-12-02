#nullable disable
namespace BrewHaven.WinForms.Forms.Rewards
{
    partial class RedeemRewardsForm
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
            this.pnlHistoryCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.flowHistory = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHistory = new System.Windows.Forms.Label();
            this.pnlHistorySearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtHistorySearch = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnApply = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlRewardsCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvRewards = new System.Windows.Forms.DataGridView();
            this.lblRewardsTitle = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.flowRedeem = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRedeem = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblRedeemHint = new System.Windows.Forms.Label();
            this.pnlTopSpacer = new System.Windows.Forms.Panel();
            this.pnlCustomerCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.flowFind = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlCustomerSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCustomerSearch = new System.Windows.Forms.TextBox();
            this.pnlHistoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.flowHistory.SuspendLayout();
            this.pnlHistorySearch.SuspendLayout();
            this.pnlSpacer.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlRewardsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRewards)).BeginInit();
            this.flowRedeem.SuspendLayout();
            this.pnlTopSpacer.SuspendLayout();
            this.pnlCustomerCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.flowFind.SuspendLayout();
            this.pnlCustomerSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHistoryCard
            // 
            this.pnlHistoryCard.Controls.Add(this.dgvHistory);
            this.pnlHistoryCard.Controls.Add(this.flowHistory);
            this.pnlHistoryCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlHistoryCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistoryCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlHistoryCard.Name = "pnlHistoryCard";
            // 
            // dgvHistory
            // 
            this.dgvHistory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvHistory_DataBindingComplete);
            // 
            // flowHistory
            // 
            this.flowHistory.Controls.Add(this.lblHistory);
            this.flowHistory.Controls.Add(this.pnlHistorySearch);
            this.flowHistory.Controls.Add(this.lblFrom);
            this.flowHistory.Controls.Add(this.dtpFrom);
            this.flowHistory.Controls.Add(this.lblTo);
            this.flowHistory.Controls.Add(this.dtpTo);
            this.flowHistory.Controls.Add(this.btnApply);
            this.flowHistory.AutoSize = true;
            this.flowHistory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowHistory.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flowHistory.Name = "flowHistory";
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblHistory.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblHistory.Text = "HISTORY";
            this.lblHistory.UseMnemonic = false;
            this.lblHistory.Name = "lblHistory";
            // 
            // pnlHistorySearch
            // 
            this.pnlHistorySearch.Controls.Add(this.txtHistorySearch);
            this.pnlHistorySearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlHistorySearch.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlHistorySearch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlHistorySearch.Size = new System.Drawing.Size(230, 36);
            this.pnlHistorySearch.Name = "pnlHistorySearch";
            // 
            // txtHistorySearch
            // 
            this.txtHistorySearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHistorySearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHistorySearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtHistorySearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtHistorySearch.PlaceholderText = "Search code, customer, item...";
            this.txtHistorySearch.Name = "txtHistorySearch";
            this.txtHistorySearch.TextChanged += new System.EventHandler(this.TxtHistorySearch_TextChanged);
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
            // btnApply
            // 
            this.btnApply.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnApply.Size = new System.Drawing.Size(100, 38);
            this.btnApply.Text = "Apply";
            this.btnApply.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnApply.Name = "btnApply";
            this.btnApply.Click += new System.EventHandler(this.BtnApply_Click);
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Size = new System.Drawing.Size(16, 16);
            this.pnlSpacer.Name = "pnlSpacer";
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.pnlRewardsCard);
            this.pnlTop.Controls.Add(this.pnlTopSpacer);
            this.pnlTop.Controls.Add(this.pnlCustomerCard);
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(1100, 330);
            this.pnlTop.Name = "pnlTop";
            // 
            // pnlRewardsCard
            // 
            this.pnlRewardsCard.Controls.Add(this.dgvRewards);
            this.pnlRewardsCard.Controls.Add(this.lblRewardsTitle);
            this.pnlRewardsCard.Controls.Add(this.lblBalance);
            this.pnlRewardsCard.Controls.Add(this.flowRedeem);
            this.pnlRewardsCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRewardsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRewardsCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRewardsCard.Name = "pnlRewardsCard";
            // 
            // dgvRewards
            // 
            this.dgvRewards.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvRewards.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRewards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRewards.AllowUserToAddRows = false;
            this.dgvRewards.AllowUserToDeleteRows = false;
            this.dgvRewards.ReadOnly = true;
            this.dgvRewards.RowHeadersVisible = false;
            this.dgvRewards.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRewards.MultiSelect = false;
            this.dgvRewards.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRewards.Name = "dgvRewards";
            this.dgvRewards.SelectionChanged += new System.EventHandler(this.DgvRewards_SelectionChanged);
            this.dgvRewards.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvRewards_DataBindingComplete);
            // 
            // lblRewardsTitle
            // 
            this.lblRewardsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRewardsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblRewardsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblRewardsTitle.Size = new System.Drawing.Size(300, 30);
            this.lblRewardsTitle.Text = "Available rewards and promos";
            this.lblRewardsTitle.UseMnemonic = false;
            this.lblRewardsTitle.Name = "lblRewardsTitle";
            // 
            // lblBalance
            // 
            this.lblBalance.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblBalance.Size = new System.Drawing.Size(300, 40);
            this.lblBalance.Text = "Select a customer to see their points";
            this.lblBalance.UseMnemonic = false;
            this.lblBalance.Name = "lblBalance";
            // 
            // flowRedeem
            // 
            this.flowRedeem.Controls.Add(this.btnRedeem);
            this.flowRedeem.Controls.Add(this.lblRedeemHint);
            this.flowRedeem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowRedeem.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowRedeem.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowRedeem.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flowRedeem.Size = new System.Drawing.Size(600, 48);
            this.flowRedeem.Name = "flowRedeem";
            // 
            // btnRedeem
            // 
            this.btnRedeem.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRedeem.Size = new System.Drawing.Size(110, 38);
            this.btnRedeem.Text = "Redeem";
            this.btnRedeem.Enabled = false;
            this.btnRedeem.Name = "btnRedeem";
            this.btnRedeem.Click += new System.EventHandler(this.BtnRedeem_Click);
            // 
            // lblRedeemHint
            // 
            this.lblRedeemHint.AutoSize = true;
            this.lblRedeemHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRedeemHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRedeemHint.Margin = new System.Windows.Forms.Padding(0, 12, 12, 0);
            this.lblRedeemHint.Text = "Select a reward or promo, then click Redeem.";
            this.lblRedeemHint.UseMnemonic = false;
            this.lblRedeemHint.Name = "lblRedeemHint";
            // 
            // pnlTopSpacer
            // 
            this.pnlTopSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlTopSpacer.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlTopSpacer.Size = new System.Drawing.Size(16, 16);
            this.pnlTopSpacer.Name = "pnlTopSpacer";
            // 
            // pnlCustomerCard
            // 
            this.pnlCustomerCard.Controls.Add(this.dgvCustomers);
            this.pnlCustomerCard.Controls.Add(this.flowFind);
            this.pnlCustomerCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCustomerCard.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlCustomerCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCustomerCard.Size = new System.Drawing.Size(360, 330);
            this.pnlCustomerCard.Name = "pnlCustomerCard";
            // 
            // dgvCustomers
            // 
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.MultiSelect = false;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.SelectionChanged += new System.EventHandler(this.DgvCustomers_SelectionChanged);
            this.dgvCustomers.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvCustomers_DataBindingComplete);
            // 
            // flowFind
            // 
            this.flowFind.Controls.Add(this.lblCustomer);
            this.flowFind.Controls.Add(this.pnlCustomerSearch);
            this.flowFind.AutoSize = true;
            this.flowFind.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowFind.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFind.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flowFind.Name = "flowFind";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblCustomer.Text = "CUSTOMER";
            this.lblCustomer.UseMnemonic = false;
            this.lblCustomer.Name = "lblCustomer";
            // 
            // pnlCustomerSearch
            // 
            this.pnlCustomerSearch.Controls.Add(this.txtCustomerSearch);
            this.pnlCustomerSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCustomerSearch.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlCustomerSearch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlCustomerSearch.Size = new System.Drawing.Size(230, 36);
            this.pnlCustomerSearch.Name = "pnlCustomerSearch";
            // 
            // txtCustomerSearch
            // 
            this.txtCustomerSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomerSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCustomerSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCustomerSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCustomerSearch.PlaceholderText = "Name, contact or email...";
            this.txtCustomerSearch.Name = "txtCustomerSearch";
            this.txtCustomerSearch.TextChanged += new System.EventHandler(this.TxtCustomerSearch_TextChanged);
            // 
            // RedeemRewardsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlHistoryCard);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.pnlTop);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Redeem Rewards";
            this.Name = "RedeemRewardsForm";
            this.Load += new System.EventHandler(this.RedeemRewardsForm_Load);
            this.pnlCustomerSearch.ResumeLayout(false);
            this.pnlCustomerSearch.PerformLayout();
            this.flowFind.ResumeLayout(false);
            this.flowFind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlCustomerCard.ResumeLayout(false);
            this.pnlCustomerCard.PerformLayout();
            this.pnlTopSpacer.ResumeLayout(false);
            this.pnlTopSpacer.PerformLayout();
            this.flowRedeem.ResumeLayout(false);
            this.flowRedeem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRewards)).EndInit();
            this.pnlRewardsCard.ResumeLayout(false);
            this.pnlRewardsCard.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlSpacer.ResumeLayout(false);
            this.pnlSpacer.PerformLayout();
            this.pnlHistorySearch.ResumeLayout(false);
            this.pnlHistorySearch.PerformLayout();
            this.flowHistory.ResumeLayout(false);
            this.flowHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.pnlHistoryCard.ResumeLayout(false);
            this.pnlHistoryCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlHistoryCard;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.FlowLayoutPanel flowHistory;
        private System.Windows.Forms.Label lblHistory;
        private BrewHaven.WinForms.Controls.InputPanel pnlHistorySearch;
        private System.Windows.Forms.TextBox txtHistorySearch;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private BrewHaven.WinForms.Controls.RoundedButton btnApply;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.Panel pnlTop;
        private BrewHaven.WinForms.Controls.CardPanel pnlRewardsCard;
        private System.Windows.Forms.DataGridView dgvRewards;
        private System.Windows.Forms.Label lblRewardsTitle;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.FlowLayoutPanel flowRedeem;
        private BrewHaven.WinForms.Controls.RoundedButton btnRedeem;
        private System.Windows.Forms.Label lblRedeemHint;
        private System.Windows.Forms.Panel pnlTopSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlCustomerCard;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.FlowLayoutPanel flowFind;
        private System.Windows.Forms.Label lblCustomer;
        private BrewHaven.WinForms.Controls.InputPanel pnlCustomerSearch;
        private System.Windows.Forms.TextBox txtCustomerSearch;
    }
}
