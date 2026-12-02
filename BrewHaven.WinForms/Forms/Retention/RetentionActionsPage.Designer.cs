#nullable disable
namespace BrewHaven.WinForms.Forms.Retention
{
    partial class RetentionActionsPage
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
            this.tabs = new BrewHaven.WinForms.Controls.Dashboard.PillTabs();
            this.pnlTabSpacer = new System.Windows.Forms.Panel();
            this.pnlAtRisk = new System.Windows.Forms.Panel();
            this.pnlAtRiskToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowAtRisk = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTrigger = new System.Windows.Forms.Label();
            this.pnlTrigger = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboTrigger = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.pnlDays = new BrewHaven.WinForms.Controls.InputPanel();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnRefresh = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblAtRiskCount = new System.Windows.Forms.Label();
            this.lblAtRiskInfo = new System.Windows.Forms.Label();
            this.pnlAtRiskSpacer = new System.Windows.Forms.Panel();
            this.pnlAtRiskGridCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.colTakeAction = new System.Windows.Forms.DataGridViewButtonColumn();
            this.dgvAtRisk = new System.Windows.Forms.DataGridView();
            this.lblAtRiskStatus = new System.Windows.Forms.Label();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.pnlHistoryToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowHistory = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblType = new System.Windows.Forms.Label();
            this.pnlType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblHistorySearch = new System.Windows.Forms.Label();
            this.pnlHistorySearch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtHistorySearch = new System.Windows.Forms.TextBox();
            this.btnHistoryRefresh = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnExport = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblHistoryCount = new System.Windows.Forms.Label();
            this.lblHistoryInfo = new System.Windows.Forms.Label();
            this.flowSummary = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlHistorySpacer = new System.Windows.Forms.Panel();
            this.pnlHistoryGridCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.colView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.lblHistoryStatus = new System.Windows.Forms.Label();
            this.pnlAtRisk.SuspendLayout();
            this.pnlAtRiskToolbar.SuspendLayout();
            this.flowAtRisk.SuspendLayout();
            this.pnlTrigger.SuspendLayout();
            this.pnlDays.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlAtRiskGridCard.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            this.pnlHistoryToolbar.SuspendLayout();
            this.flowHistory.SuspendLayout();
            this.pnlType.SuspendLayout();
            this.pnlHistorySearch.SuspendLayout();
            this.flowSummary.SuspendLayout();
            this.pnlHistoryGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtRisk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabs.Size = new System.Drawing.Size(1000, 46);
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.Tabs_SelectedIndexChanged);
            this.tabs.Name = "tabs";
            // 
            // pnlTabSpacer
            // 
            this.pnlTabSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlTabSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabSpacer.Size = new System.Drawing.Size(12, 10);
            this.pnlTabSpacer.Name = "pnlTabSpacer";
            // 
            // pnlAtRisk
            // 
            this.pnlAtRisk.Controls.Add(this.pnlAtRiskGridCard);
            this.pnlAtRisk.Controls.Add(this.pnlAtRiskSpacer);
            this.pnlAtRisk.Controls.Add(this.lblAtRiskInfo);
            this.pnlAtRisk.Controls.Add(this.pnlAtRiskToolbar);
            this.pnlAtRisk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlAtRisk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAtRisk.Name = "pnlAtRisk";
            // 
            // pnlAtRiskToolbar
            // 
            this.pnlAtRiskToolbar.Controls.Add(this.flowAtRisk);
            this.pnlAtRiskToolbar.AutoSize = true;
            this.pnlAtRiskToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlAtRiskToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlAtRiskToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAtRiskToolbar.MinimumSize = new System.Drawing.Size(0, 64);
            this.pnlAtRiskToolbar.Padding = new System.Windows.Forms.Padding(12);
            this.pnlAtRiskToolbar.Name = "pnlAtRiskToolbar";
            // 
            // flowAtRisk
            // 
            this.flowAtRisk.Controls.Add(this.lblTrigger);
            this.flowAtRisk.Controls.Add(this.pnlTrigger);
            this.flowAtRisk.Controls.Add(this.lblDays);
            this.flowAtRisk.Controls.Add(this.pnlDays);
            this.flowAtRisk.Controls.Add(this.lblSearch);
            this.flowAtRisk.Controls.Add(this.pnlSearch);
            this.flowAtRisk.Controls.Add(this.btnRefresh);
            this.flowAtRisk.Controls.Add(this.lblAtRiskCount);
            this.flowAtRisk.AutoSize = true;
            this.flowAtRisk.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowAtRisk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowAtRisk.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowAtRisk.Margin = new System.Windows.Forms.Padding(0);
            this.flowAtRisk.Name = "flowAtRisk";
            //
            // lblTrigger
            //
            this.lblTrigger.AutoSize = true;
            this.lblTrigger.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTrigger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTrigger.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblTrigger.Text = "TRIGGER";
            this.lblTrigger.UseMnemonic = false;
            this.lblTrigger.Name = "lblTrigger";
            //
            // pnlTrigger
            //
            this.pnlTrigger.Controls.Add(this.cboTrigger);
            this.pnlTrigger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTrigger.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlTrigger.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlTrigger.Size = new System.Drawing.Size(170, 38);
            this.pnlTrigger.Name = "pnlTrigger";
            //
            // cboTrigger
            //
            this.cboTrigger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTrigger.SelectedIndexChanged += new System.EventHandler(this.CboTrigger_SelectedIndexChanged);
            this.cboTrigger.Name = "cboTrigger";
            //
            // lblDays
            //
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDays.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblDays.Text = "INACTIVE FOR (DAYS)";
            this.lblDays.UseMnemonic = false;
            this.lblDays.Name = "lblDays";
            // 
            // pnlDays
            // 
            this.pnlDays.Controls.Add(this.numDays);
            this.pnlDays.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlDays.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlDays.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlDays.Size = new System.Drawing.Size(90, 38);
            this.pnlDays.Name = "pnlDays";
            // 
            // numDays
            // 
            this.numDays.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numDays.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            this.numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDays.Value = new decimal(new int[] { 30, 0, 0, 0 });
            this.numDays.ValueChanged += new System.EventHandler(this.NumDays_ValueChanged);
            this.numDays.Name = "numDays";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblSearch.Text = "SEARCH";
            this.lblSearch.UseMnemonic = false;
            this.lblSearch.Name = "lblSearch";
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlSearch.Size = new System.Drawing.Size(260, 38);
            this.pnlSearch.Name = "pnlSearch";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSearch.PlaceholderText = "Name, contact or email...";
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
            this.txtSearch.Name = "txtSearch";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(110, 38);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            this.btnRefresh.Name = "btnRefresh";
            // 
            // lblAtRiskCount
            // 
            this.lblAtRiskCount.AutoSize = true;
            this.lblAtRiskCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAtRiskCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblAtRiskCount.Margin = new System.Windows.Forms.Padding(12, 12, 0, 0);
            this.lblAtRiskCount.Text = "";
            this.lblAtRiskCount.UseMnemonic = false;
            this.lblAtRiskCount.Name = "lblAtRiskCount";
            // 
            // lblAtRiskInfo
            // 
            this.lblAtRiskInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAtRiskInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAtRiskInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblAtRiskInfo.Padding = new System.Windows.Forms.Padding(2, 8, 0, 0);
            this.lblAtRiskInfo.Size = new System.Drawing.Size(600, 34);
            this.lblAtRiskInfo.Text = "";
            this.lblAtRiskInfo.UseMnemonic = false;
            this.lblAtRiskInfo.Name = "lblAtRiskInfo";
            // 
            // pnlAtRiskSpacer
            // 
            this.pnlAtRiskSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlAtRiskSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAtRiskSpacer.Size = new System.Drawing.Size(12, 8);
            this.pnlAtRiskSpacer.Name = "pnlAtRiskSpacer";
            // 
            // pnlAtRiskGridCard
            // 
            this.pnlAtRiskGridCard.Controls.Add(this.dgvAtRisk);
            this.pnlAtRiskGridCard.Controls.Add(this.lblAtRiskStatus);
            this.pnlAtRiskGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlAtRiskGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAtRiskGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlAtRiskGridCard.Name = "pnlAtRiskGridCard";
            // 
            // colTakeAction
            // 
            this.colTakeAction.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colTakeAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colTakeAction.HeaderText = "";
            this.colTakeAction.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colTakeAction.Tag = "Primary";
            this.colTakeAction.Text = "Take Action";
            this.colTakeAction.UseColumnTextForButtonValue = true;
            this.colTakeAction.Width = 120;
            this.colTakeAction.Name = "colTakeAction";
            // 
            // dgvAtRisk
            // 
            this.dgvAtRisk.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colTakeAction });
            this.dgvAtRisk.AllowUserToAddRows = false;
            this.dgvAtRisk.AllowUserToDeleteRows = false;
            this.dgvAtRisk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAtRisk.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvAtRisk.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAtRisk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAtRisk.MultiSelect = false;
            this.dgvAtRisk.ReadOnly = true;
            this.dgvAtRisk.RowHeadersVisible = false;
            this.dgvAtRisk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAtRisk.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvAtRisk_CellClick);
            this.dgvAtRisk.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvAtRisk_CellDoubleClick);
            this.dgvAtRisk.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvAtRisk_DataBindingComplete);
            this.dgvAtRisk.Name = "dgvAtRisk";
            // 
            // lblAtRiskStatus
            // 
            this.lblAtRiskStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblAtRiskStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAtRiskStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAtRiskStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblAtRiskStatus.Size = new System.Drawing.Size(600, 44);
            this.lblAtRiskStatus.Text = "";
            this.lblAtRiskStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAtRiskStatus.UseMnemonic = false;
            this.lblAtRiskStatus.Visible = false;
            this.lblAtRiskStatus.Name = "lblAtRiskStatus";
            // 
            // pnlHistory
            // 
            this.pnlHistory.Controls.Add(this.pnlHistoryGridCard);
            this.pnlHistory.Controls.Add(this.pnlHistorySpacer);
            this.pnlHistory.Controls.Add(this.flowSummary);
            this.pnlHistory.Controls.Add(this.lblHistoryInfo);
            this.pnlHistory.Controls.Add(this.pnlHistoryToolbar);
            this.pnlHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistory.Visible = false;
            this.pnlHistory.Name = "pnlHistory";
            // 
            // pnlHistoryToolbar
            // 
            this.pnlHistoryToolbar.Controls.Add(this.flowHistory);
            this.pnlHistoryToolbar.AutoSize = true;
            this.pnlHistoryToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlHistoryToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlHistoryToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHistoryToolbar.MinimumSize = new System.Drawing.Size(0, 64);
            this.pnlHistoryToolbar.Padding = new System.Windows.Forms.Padding(12);
            this.pnlHistoryToolbar.Name = "pnlHistoryToolbar";
            // 
            // flowHistory
            // 
            this.flowHistory.Controls.Add(this.lblFrom);
            this.flowHistory.Controls.Add(this.dtpFrom);
            this.flowHistory.Controls.Add(this.lblTo);
            this.flowHistory.Controls.Add(this.dtpTo);
            this.flowHistory.Controls.Add(this.lblType);
            this.flowHistory.Controls.Add(this.pnlType);
            this.flowHistory.Controls.Add(this.lblHistorySearch);
            this.flowHistory.Controls.Add(this.pnlHistorySearch);
            this.flowHistory.Controls.Add(this.btnHistoryRefresh);
            this.flowHistory.Controls.Add(this.btnExport);
            this.flowHistory.Controls.Add(this.lblHistoryCount);
            this.flowHistory.AutoSize = true;
            this.flowHistory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowHistory.Margin = new System.Windows.Forms.Padding(0);
            this.flowHistory.Name = "flowHistory";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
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
            this.dtpFrom.ValueChanged += new System.EventHandler(this.HistoryFilter_Changed);
            this.dtpFrom.Name = "dtpFrom";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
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
            this.dtpTo.ValueChanged += new System.EventHandler(this.HistoryFilter_Changed);
            this.dtpTo.Name = "dtpTo";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblType.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblType.Text = "ACTION TYPE";
            this.lblType.UseMnemonic = false;
            this.lblType.Name = "lblType";
            // 
            // pnlType
            // 
            this.pnlType.Controls.Add(this.cboType);
            this.pnlType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlType.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlType.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlType.Size = new System.Drawing.Size(190, 38);
            this.pnlType.Name = "pnlType";
            // 
            // cboType
            // 
            this.cboType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.HistoryFilter_Changed);
            this.cboType.Name = "cboType";
            // 
            // lblHistorySearch
            // 
            this.lblHistorySearch.AutoSize = true;
            this.lblHistorySearch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblHistorySearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblHistorySearch.Margin = new System.Windows.Forms.Padding(0, 11, 8, 0);
            this.lblHistorySearch.Text = "SEARCH";
            this.lblHistorySearch.UseMnemonic = false;
            this.lblHistorySearch.Name = "lblHistorySearch";
            // 
            // pnlHistorySearch
            // 
            this.pnlHistorySearch.Controls.Add(this.txtHistorySearch);
            this.pnlHistorySearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlHistorySearch.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlHistorySearch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlHistorySearch.Size = new System.Drawing.Size(220, 38);
            this.pnlHistorySearch.Name = "pnlHistorySearch";
            // 
            // txtHistorySearch
            // 
            this.txtHistorySearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtHistorySearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHistorySearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHistorySearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtHistorySearch.PlaceholderText = "Customer, reason, staff...";
            this.txtHistorySearch.TextChanged += new System.EventHandler(this.TxtHistorySearch_TextChanged);
            this.txtHistorySearch.Name = "txtHistorySearch";
            // 
            // btnHistoryRefresh
            // 
            this.btnHistoryRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnHistoryRefresh.Size = new System.Drawing.Size(100, 38);
            this.btnHistoryRefresh.Text = "Refresh";
            this.btnHistoryRefresh.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnHistoryRefresh.Click += new System.EventHandler(this.HistoryFilter_Changed);
            this.btnHistoryRefresh.Name = "btnHistoryRefresh";
            // 
            // btnExport
            // 
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(140, 38);
            this.btnExport.Text = "Export to CSV";
            this.btnExport.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            this.btnExport.Name = "btnExport";
            // 
            // lblHistoryCount
            // 
            this.lblHistoryCount.AutoSize = true;
            this.lblHistoryCount.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHistoryCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblHistoryCount.Margin = new System.Windows.Forms.Padding(12, 12, 0, 0);
            this.lblHistoryCount.Text = "";
            this.lblHistoryCount.UseMnemonic = false;
            this.lblHistoryCount.Name = "lblHistoryCount";
            // 
            // lblHistoryInfo
            // 
            this.lblHistoryInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHistoryInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblHistoryInfo.Padding = new System.Windows.Forms.Padding(2, 8, 0, 0);
            this.lblHistoryInfo.Size = new System.Drawing.Size(600, 50);
            this.lblHistoryInfo.Text = "Outcome: Returned = a paid order after the action  ·  Pending = no order yet, under 30 days  ·  No Response = 30 days with no order.\nSuccess rate = Returned ÷ (Returned + No Response). Click a figure to filter the list.";
            this.lblHistoryInfo.UseMnemonic = false;
            this.lblHistoryInfo.Name = "lblHistoryInfo";
            // 
            // flowSummary
            // 
            this.flowSummary.AutoSize = true;
            this.flowSummary.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowSummary.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flowSummary.Name = "flowSummary";
            // 
            // pnlHistorySpacer
            // 
            this.pnlHistorySpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlHistorySpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHistorySpacer.Size = new System.Drawing.Size(12, 6);
            this.pnlHistorySpacer.Name = "pnlHistorySpacer";
            // 
            // pnlHistoryGridCard
            // 
            this.pnlHistoryGridCard.Controls.Add(this.dgvHistory);
            this.pnlHistoryGridCard.Controls.Add(this.lblHistoryStatus);
            this.pnlHistoryGridCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlHistoryGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHistoryGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlHistoryGridCard.Name = "pnlHistoryGridCard";
            // 
            // colView
            // 
            this.colView.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colView.HeaderText = "";
            this.colView.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colView.Tag = "Secondary";
            this.colView.Text = "View";
            this.colView.UseColumnTextForButtonValue = true;
            this.colView.Width = 80;
            this.colView.Name = "colView";
            // 
            // dgvHistory
            // 
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colView });
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvHistory_CellClick);
            this.dgvHistory.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvHistory_CellDoubleClick);
            this.dgvHistory.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvHistory_CellFormatting);
            this.dgvHistory.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvHistory_DataBindingComplete);
            this.dgvHistory.Name = "dgvHistory";
            // 
            // lblHistoryStatus
            // 
            this.lblHistoryStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblHistoryStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHistoryStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblHistoryStatus.Size = new System.Drawing.Size(600, 44);
            this.lblHistoryStatus.Text = "";
            this.lblHistoryStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHistoryStatus.UseMnemonic = false;
            this.lblHistoryStatus.Visible = false;
            this.lblHistoryStatus.Name = "lblHistoryStatus";
            // 
            // RetentionActionsPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.pnlHistory);
            this.Controls.Add(this.pnlAtRisk);
            this.Controls.Add(this.pnlTabSpacer);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Retention Actions";
            this.Load += new System.EventHandler(this.RetentionActionsPage_Load);
            this.Name = "RetentionActionsPage";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtRisk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            this.pnlHistoryGridCard.ResumeLayout(false);
            this.pnlHistoryGridCard.PerformLayout();
            this.flowSummary.ResumeLayout(false);
            this.flowSummary.PerformLayout();
            this.pnlHistorySearch.ResumeLayout(false);
            this.pnlHistorySearch.PerformLayout();
            this.pnlType.ResumeLayout(false);
            this.pnlType.PerformLayout();
            this.flowHistory.ResumeLayout(false);
            this.flowHistory.PerformLayout();
            this.pnlHistoryToolbar.ResumeLayout(false);
            this.pnlHistoryToolbar.PerformLayout();
            this.pnlHistory.ResumeLayout(false);
            this.pnlHistory.PerformLayout();
            this.pnlAtRiskGridCard.ResumeLayout(false);
            this.pnlAtRiskGridCard.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlTrigger.ResumeLayout(false);
            this.pnlDays.ResumeLayout(false);
            this.pnlDays.PerformLayout();
            this.flowAtRisk.ResumeLayout(false);
            this.flowAtRisk.PerformLayout();
            this.pnlAtRiskToolbar.ResumeLayout(false);
            this.pnlAtRiskToolbar.PerformLayout();
            this.pnlAtRisk.ResumeLayout(false);
            this.pnlAtRisk.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.Dashboard.PillTabs tabs;
        private System.Windows.Forms.Panel pnlTabSpacer;
        private System.Windows.Forms.Panel pnlAtRisk;
        private BrewHaven.WinForms.Controls.CardPanel pnlAtRiskToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowAtRisk;
        private System.Windows.Forms.Label lblTrigger;
        private BrewHaven.WinForms.Controls.InputPanel pnlTrigger;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboTrigger;
        private System.Windows.Forms.Label lblDays;
        private BrewHaven.WinForms.Controls.InputPanel pnlDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Label lblSearch;
        private BrewHaven.WinForms.Controls.InputPanel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private BrewHaven.WinForms.Controls.RoundedButton btnRefresh;
        private System.Windows.Forms.Label lblAtRiskCount;
        private System.Windows.Forms.Label lblAtRiskInfo;
        private System.Windows.Forms.Panel pnlAtRiskSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlAtRiskGridCard;
        private System.Windows.Forms.DataGridViewButtonColumn colTakeAction;
        private System.Windows.Forms.DataGridView dgvAtRisk;
        private System.Windows.Forms.Label lblAtRiskStatus;
        private System.Windows.Forms.Panel pnlHistory;
        private BrewHaven.WinForms.Controls.CardPanel pnlHistoryToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowHistory;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblType;
        private BrewHaven.WinForms.Controls.InputPanel pnlType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboType;
        private System.Windows.Forms.Label lblHistorySearch;
        private BrewHaven.WinForms.Controls.InputPanel pnlHistorySearch;
        private System.Windows.Forms.TextBox txtHistorySearch;
        private BrewHaven.WinForms.Controls.RoundedButton btnHistoryRefresh;
        private BrewHaven.WinForms.Controls.RoundedButton btnExport;
        private System.Windows.Forms.Label lblHistoryCount;
        private System.Windows.Forms.Label lblHistoryInfo;
        private System.Windows.Forms.FlowLayoutPanel flowSummary;
        private System.Windows.Forms.Panel pnlHistorySpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlHistoryGridCard;
        private System.Windows.Forms.DataGridViewButtonColumn colView;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Label lblHistoryStatus;
    }
}
