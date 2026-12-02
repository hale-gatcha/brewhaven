#nullable disable
namespace BrewHaven.WinForms.Forms.Customers
{
    partial class CustomerHistoryForm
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
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlOrdersCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.pnlRightSpacer = new System.Windows.Forms.Panel();
            this.pnlPrefCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.lblPreferences = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlLeftSpacer = new System.Windows.Forms.Panel();
            this.pnlLeftCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.flowFind = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFind = new System.Windows.Forms.Label();
            this.pnlSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlRight.SuspendLayout();
            this.pnlOrdersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.pnlRightSpacer.SuspendLayout();
            this.pnlPrefCard.SuspendLayout();
            this.pnlLeftSpacer.SuspendLayout();
            this.pnlLeftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.flowFind.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.pnlOrdersCard);
            this.pnlRight.Controls.Add(this.pnlRightSpacer);
            this.pnlRight.Controls.Add(this.pnlPrefCard);
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Name = "pnlRight";
            // 
            // pnlOrdersCard
            // 
            this.pnlOrdersCard.Controls.Add(this.dgvOrders);
            this.pnlOrdersCard.Controls.Add(this.lblOrdersTitle);
            this.pnlOrdersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlOrdersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrdersCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlOrdersCard.Name = "pnlOrdersCard";
            // 
            // dgvOrders
            // 
            this.dgvOrders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvOrders_CellDoubleClick);
            this.dgvOrders.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvOrders_DataBindingComplete);
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblOrdersTitle.Size = new System.Drawing.Size(300, 30);
            this.lblOrdersTitle.Text = "Past orders  (double-click an order for details)";
            this.lblOrdersTitle.UseMnemonic = false;
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            // 
            // pnlRightSpacer
            // 
            this.pnlRightSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlRightSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRightSpacer.Size = new System.Drawing.Size(12, 12);
            this.pnlRightSpacer.Name = "pnlRightSpacer";
            // 
            // pnlPrefCard
            // 
            this.pnlPrefCard.Controls.Add(this.lblPreferences);
            this.pnlPrefCard.Controls.Add(this.lblCustomer);
            this.pnlPrefCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPrefCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPrefCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlPrefCard.Size = new System.Drawing.Size(700, 196);
            this.pnlPrefCard.Name = "pnlPrefCard";
            // 
            // lblPreferences
            // 
            this.lblPreferences.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreferences.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblPreferences.Text = "Their preferences and past orders will appear here.";
            this.lblPreferences.UseMnemonic = false;
            this.lblPreferences.Name = "lblPreferences";
            // 
            // lblCustomer
            // 
            this.lblCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblCustomer.Size = new System.Drawing.Size(300, 34);
            this.lblCustomer.Text = "Select a customer";
            this.lblCustomer.UseMnemonic = false;
            this.lblCustomer.Name = "lblCustomer";
            // 
            // pnlLeftSpacer
            // 
            this.pnlLeftSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlLeftSpacer.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftSpacer.Size = new System.Drawing.Size(16, 16);
            this.pnlLeftSpacer.Name = "pnlLeftSpacer";
            // 
            // pnlLeftCard
            // 
            this.pnlLeftCard.Controls.Add(this.dgvCustomers);
            this.pnlLeftCard.Controls.Add(this.flowFind);
            this.pnlLeftCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlLeftCard.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlLeftCard.Size = new System.Drawing.Size(360, 640);
            this.pnlLeftCard.Name = "pnlLeftCard";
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
            this.flowFind.Controls.Add(this.lblFind);
            this.flowFind.Controls.Add(this.pnlSearch);
            this.flowFind.AutoSize = true;
            this.flowFind.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowFind.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowFind.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.flowFind.Name = "flowFind";
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblFind.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblFind.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblFind.Text = "FIND";
            this.lblFind.UseMnemonic = false;
            this.lblFind.Name = "lblFind";
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlSearch.Size = new System.Drawing.Size(260, 36);
            this.pnlSearch.Name = "pnlSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSearch.PlaceholderText = "Name, contact or email...";
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
            // 
            // CustomerHistoryForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeftSpacer);
            this.Controls.Add(this.pnlLeftCard);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "View Customer History";
            this.Name = "CustomerHistoryForm";
            this.Load += new System.EventHandler(this.CustomerHistoryForm_Load);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.flowFind.ResumeLayout(false);
            this.flowFind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.pnlLeftCard.ResumeLayout(false);
            this.pnlLeftCard.PerformLayout();
            this.pnlLeftSpacer.ResumeLayout(false);
            this.pnlLeftSpacer.PerformLayout();
            this.pnlPrefCard.ResumeLayout(false);
            this.pnlPrefCard.PerformLayout();
            this.pnlRightSpacer.ResumeLayout(false);
            this.pnlRightSpacer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.pnlOrdersCard.ResumeLayout(false);
            this.pnlOrdersCard.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlRight;
        private BrewHaven.WinForms.Controls.CardPanel pnlOrdersCard;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Panel pnlRightSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlPrefCard;
        private System.Windows.Forms.Label lblPreferences;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Panel pnlLeftSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlLeftCard;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.FlowLayoutPanel flowFind;
        private System.Windows.Forms.Label lblFind;
        private BrewHaven.WinForms.Controls.InputPanel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
    }
}
