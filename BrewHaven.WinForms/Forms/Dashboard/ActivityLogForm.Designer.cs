#nullable disable
namespace BrewHaven.WinForms.Forms.Dashboard
{
    partial class ActivityLogForm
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
            this.dgvActivity = new System.Windows.Forms.DataGridView();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnRefresh = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlGridCard
            //
            this.pnlGridCard.Controls.Add(this.dgvActivity);
            this.pnlGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGridCard.Name = "pnlGridCard";
            //
            // dgvActivity
            //
            this.dgvActivity.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvActivity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActivity.AllowUserToAddRows = false;
            this.dgvActivity.AllowUserToDeleteRows = false;
            this.dgvActivity.ReadOnly = true;
            this.dgvActivity.RowHeadersVisible = false;
            this.dgvActivity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActivity.MultiSelect = false;
            this.dgvActivity.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActivity.Name = "dgvActivity";
            this.dgvActivity.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvActivity_DataBindingComplete);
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
            this.flowToolbar.Controls.Add(this.lblFrom);
            this.flowToolbar.Controls.Add(this.dtpFrom);
            this.flowToolbar.Controls.Add(this.lblTo);
            this.flowToolbar.Controls.Add(this.dtpTo);
            this.flowToolbar.Controls.Add(this.btnRefresh);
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
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(0, 3, 16, 0);
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlSearch.Size = new System.Drawing.Size(280, 36);
            this.pnlSearch.Name = "pnlSearch";
            //
            // txtSearch
            //
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSearch.PlaceholderText = "Search activity, description, user...";
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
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
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 6, 16, 0);
            this.dtpTo.Size = new System.Drawing.Size(140, 27);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ValueChanged += new System.EventHandler(this.Filter_Changed);
            //
            // btnRefresh
            //
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(110, 38);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCount.Margin = new System.Windows.Forms.Padding(12, 12, 0, 0);
            this.lblCount.Text = "";
            this.lblCount.UseMnemonic = false;
            this.lblCount.Name = "lblCount";
            //
            // ActivityLogForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.pnlToolbar);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Activity Log";
            this.Name = "ActivityLogForm";
            this.Load += new System.EventHandler(this.ActivityLogForm_Load);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlGridCard;
        private System.Windows.Forms.DataGridView dgvActivity;
        private System.Windows.Forms.Panel pnlSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblSearch;
        private BrewHaven.WinForms.Controls.InputPanel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private BrewHaven.WinForms.Controls.RoundedButton btnRefresh;
        private System.Windows.Forms.Label lblCount;
    }
}
