#nullable disable
namespace BrewHaven.WinForms.Forms.Retention
{
    partial class ActionDialog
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.tlpFields = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlCustomer = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCustomer = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.lblTrigger = new System.Windows.Forms.Label();
            this.pnlTrigger = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtTrigger = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.lblHistory = new System.Windows.Forms.Label();
            this.pnlHistory = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtHistory = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.lblActionType = new System.Windows.Forms.Label();
            this.pnlActionType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboActionType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblPromo = new System.Windows.Forms.Label();
            this.pnlPromo = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboPromo = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblPromoHint = new System.Windows.Forms.Label();
            this.lblPoints = new System.Windows.Forms.Label();
            this.pnlPoints = new BrewHaven.WinForms.Controls.InputPanel();
            this.numPoints = new System.Windows.Forms.NumericUpDown();
            this.lblPointsHint = new System.Windows.Forms.Label();
            this.lblReason = new System.Windows.Forms.Label();
            this.pnlReason = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblReasonCount = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.pnlDate = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtDate = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.pnlCreatedBy = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCreatedBy = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlGap = new System.Windows.Forms.Panel();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlCard.SuspendLayout();
            this.tlpFields.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.pnlTrigger.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            this.pnlActionType.SuspendLayout();
            this.pnlPromo.SuspendLayout();
            this.pnlPoints.SuspendLayout();
            this.pnlReason.SuspendLayout();
            this.pnlDate.SuspendLayout();
            this.pnlCreatedBy.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTitle.Size = new System.Drawing.Size(560, 40);
            this.lblTitle.Text = "Take a retention action";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblSubtitle.Size = new System.Drawing.Size(560, 30);
            this.lblSubtitle.Text = "The customer and trigger come from the At-Risk Customers report. Explain in the Reason why this action fits.";
            this.lblSubtitle.UseMnemonic = false;
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // pnlCard
            // 
            this.pnlCard.Controls.Add(this.tlpFields);
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Padding = new System.Windows.Forms.Padding(20, 16, 20, 12);
            this.pnlCard.Name = "pnlCard";
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.Controls.Add(this.lblCustomer, 0, 0);
            this.tlpFields.Controls.Add(this.pnlCustomer, 1, 0);
            this.tlpFields.Controls.Add(this.lblTrigger, 0, 1);
            this.tlpFields.Controls.Add(this.pnlTrigger, 1, 1);
            this.tlpFields.Controls.Add(this.lblHistory, 0, 2);
            this.tlpFields.Controls.Add(this.pnlHistory, 1, 2);
            this.tlpFields.Controls.Add(this.lblActionType, 0, 3);
            this.tlpFields.Controls.Add(this.pnlActionType, 1, 3);
            this.tlpFields.Controls.Add(this.lblPromo, 0, 4);
            this.tlpFields.Controls.Add(this.pnlPromo, 1, 4);
            this.tlpFields.Controls.Add(this.lblPromoHint, 1, 5);
            this.tlpFields.Controls.Add(this.lblPoints, 0, 6);
            this.tlpFields.Controls.Add(this.pnlPoints, 1, 6);
            this.tlpFields.Controls.Add(this.lblPointsHint, 1, 7);
            this.tlpFields.Controls.Add(this.lblReason, 0, 8);
            this.tlpFields.Controls.Add(this.pnlReason, 1, 8);
            this.tlpFields.Controls.Add(this.lblReasonCount, 1, 9);
            this.tlpFields.Controls.Add(this.lblDate, 0, 10);
            this.tlpFields.Controls.Add(this.pnlDate, 1, 10);
            this.tlpFields.Controls.Add(this.lblCreatedBy, 0, 11);
            this.tlpFields.Controls.Add(this.pnlCreatedBy, 1, 11);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.RowCount = 12;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.Name = "tlpFields";
            // 
            // lblCustomer
            // 
            this.lblCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblCustomer.Text = "CUSTOMER";
            this.lblCustomer.UseMnemonic = false;
            this.lblCustomer.Name = "lblCustomer";
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.Controls.Add(this.txtCustomer);
            this.pnlCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCustomer.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlCustomer.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlCustomer.Size = new System.Drawing.Size(380, 38);
            this.pnlCustomer.Name = "pnlCustomer";
            // 
            // txtCustomer
            // 
            this.txtCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCustomer.TabStop = false;
            this.txtCustomer.Name = "txtCustomer";
            // 
            // lblTrigger
            // 
            this.lblTrigger.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTrigger.AutoSize = true;
            this.lblTrigger.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTrigger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTrigger.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblTrigger.Text = "TRIGGER";
            this.lblTrigger.UseMnemonic = false;
            this.lblTrigger.Name = "lblTrigger";
            // 
            // pnlTrigger
            // 
            this.pnlTrigger.Controls.Add(this.txtTrigger);
            this.pnlTrigger.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTrigger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTrigger.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlTrigger.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlTrigger.Size = new System.Drawing.Size(380, 38);
            this.pnlTrigger.Name = "pnlTrigger";
            // 
            // txtTrigger
            // 
            this.txtTrigger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtTrigger.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTrigger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrigger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtTrigger.TabStop = false;
            this.txtTrigger.Name = "txtTrigger";
            // 
            // lblHistory
            // 
            this.lblHistory.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblHistory.AutoSize = true;
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblHistory.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblHistory.Text = "CUSTOMER DATA";
            this.lblHistory.UseMnemonic = false;
            this.lblHistory.Name = "lblHistory";
            // 
            // pnlHistory
            // 
            this.pnlHistory.Controls.Add(this.txtHistory);
            this.pnlHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlHistory.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlHistory.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlHistory.Size = new System.Drawing.Size(380, 38);
            this.pnlHistory.Name = "pnlHistory";
            // 
            // txtHistory
            // 
            this.txtHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtHistory.TabStop = false;
            this.txtHistory.Name = "txtHistory";
            // 
            // lblActionType
            // 
            this.lblActionType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblActionType.AutoSize = true;
            this.lblActionType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblActionType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblActionType.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblActionType.Text = "ACTION TYPE *";
            this.lblActionType.UseMnemonic = false;
            this.lblActionType.Name = "lblActionType";
            // 
            // pnlActionType
            // 
            this.pnlActionType.Controls.Add(this.cboActionType);
            this.pnlActionType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlActionType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlActionType.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlActionType.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlActionType.Size = new System.Drawing.Size(380, 38);
            this.pnlActionType.Name = "pnlActionType";
            // 
            // cboActionType
            // 
            this.cboActionType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboActionType.TabIndex = 0;
            this.cboActionType.SelectedIndexChanged += new System.EventHandler(this.CboActionType_SelectedIndexChanged);
            this.cboActionType.Name = "cboActionType";
            // 
            // lblPromo
            // 
            this.lblPromo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPromo.AutoSize = true;
            this.lblPromo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPromo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPromo.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblPromo.Text = "PROMO *";
            this.lblPromo.UseMnemonic = false;
            this.lblPromo.Name = "lblPromo";
            // 
            // pnlPromo
            // 
            this.pnlPromo.Controls.Add(this.cboPromo);
            this.pnlPromo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPromo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPromo.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlPromo.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlPromo.Size = new System.Drawing.Size(380, 38);
            this.pnlPromo.Name = "pnlPromo";
            // 
            // cboPromo
            // 
            this.cboPromo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPromo.TabIndex = 1;
            this.cboPromo.Name = "cboPromo";
            // 
            // lblPromoHint
            // 
            this.lblPromoHint.AutoSize = true;
            this.lblPromoHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPromoHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPromoHint.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblPromoHint.MaximumSize = new System.Drawing.Size(380, 0);
            this.lblPromoHint.Text = "Loading promos...";
            this.lblPromoHint.UseMnemonic = false;
            this.lblPromoHint.Name = "lblPromoHint";
            // 
            // lblPoints
            // 
            this.lblPoints.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPoints.AutoSize = true;
            this.lblPoints.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPoints.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblPoints.Text = "BONUS POINTS *";
            this.lblPoints.UseMnemonic = false;
            this.lblPoints.Name = "lblPoints";
            // 
            // pnlPoints
            // 
            this.pnlPoints.Controls.Add(this.numPoints);
            this.pnlPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPoints.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlPoints.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlPoints.Size = new System.Drawing.Size(380, 38);
            this.pnlPoints.Name = "pnlPoints";
            // 
            // numPoints
            // 
            this.numPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numPoints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numPoints.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numPoints.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPoints.Value = new decimal(new int[] { 50, 0, 0, 0 });
            this.numPoints.TabIndex = 2;
            this.numPoints.Name = "numPoints";
            // 
            // lblPointsHint
            // 
            this.lblPointsHint.AutoSize = true;
            this.lblPointsHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPointsHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPointsHint.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblPointsHint.MaximumSize = new System.Drawing.Size(380, 0);
            this.lblPointsHint.Text = "1 to 500 points, added to the customer's loyalty balance when you save.";
            this.lblPointsHint.UseMnemonic = false;
            this.lblPointsHint.Name = "lblPointsHint";
            // 
            // lblReason
            // 
            this.lblReason.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReason.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblReason.Text = "REASON *";
            this.lblReason.UseMnemonic = false;
            this.lblReason.Name = "lblReason";
            // 
            // pnlReason
            // 
            this.pnlReason.Controls.Add(this.txtReason);
            this.pnlReason.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlReason.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlReason.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlReason.Size = new System.Drawing.Size(380, 116);
            this.pnlReason.Name = "pnlReason";
            // 
            // txtReason
            // 
            this.txtReason.AcceptsReturn = true;
            this.txtReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtReason.MaxLength = 1000;
            this.txtReason.Multiline = true;
            this.txtReason.PlaceholderText = "e.g. Customer used to order weekly but has not visited for 45 days; offering a promo to bring them back.";
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.TabIndex = 3;
            this.txtReason.TextChanged += new System.EventHandler(this.TxtReason_TextChanged);
            this.txtReason.Name = "txtReason";
            // 
            // lblReasonCount
            // 
            this.lblReasonCount.AutoSize = true;
            this.lblReasonCount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblReasonCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReasonCount.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblReasonCount.MaximumSize = new System.Drawing.Size(380, 0);
            this.lblReasonCount.Text = "";
            this.lblReasonCount.UseMnemonic = false;
            this.lblReasonCount.Name = "lblReasonCount";
            // 
            // lblDate
            // 
            this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDate.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblDate.Text = "DATE";
            this.lblDate.UseMnemonic = false;
            this.lblDate.Name = "lblDate";
            // 
            // pnlDate
            // 
            this.pnlDate.Controls.Add(this.txtDate);
            this.pnlDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlDate.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlDate.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlDate.Size = new System.Drawing.Size(380, 38);
            this.pnlDate.Name = "pnlDate";
            // 
            // txtDate
            // 
            this.txtDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtDate.TabStop = false;
            this.txtDate.Name = "txtDate";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCreatedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCreatedBy.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblCreatedBy.Text = "CREATED BY";
            this.lblCreatedBy.UseMnemonic = false;
            this.lblCreatedBy.Name = "lblCreatedBy";
            // 
            // pnlCreatedBy
            // 
            this.pnlCreatedBy.Controls.Add(this.txtCreatedBy);
            this.pnlCreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCreatedBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCreatedBy.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.pnlCreatedBy.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlCreatedBy.Size = new System.Drawing.Size(380, 38);
            this.pnlCreatedBy.Name = "pnlCreatedBy";
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCreatedBy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCreatedBy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCreatedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCreatedBy.TabStop = false;
            this.txtCreatedBy.Name = "txtCreatedBy";
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.pnlGap);
            this.pnlButtons.Controls.Add(this.btnSave);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.pnlButtons.Size = new System.Drawing.Size(560, 54);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Text = "Save";
            this.btnSave.TabIndex = 4;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            this.btnSave.Name = "btnSave";
            // 
            // pnlGap
            // 
            this.pnlGap.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlGap.Size = new System.Drawing.Size(10, 40);
            this.pnlGap.Name = "pnlGap";
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Name = "btnCancel";
            // 
            // ActionDialog
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(640, 720);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Padding = new System.Windows.Forms.Padding(24, 14, 24, 20);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Take Action";
            this.Load += new System.EventHandler(this.ActionDialog_Load);
            this.Name = "ActionDialog";
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.pnlCreatedBy.ResumeLayout(false);
            this.pnlCreatedBy.PerformLayout();
            this.pnlDate.ResumeLayout(false);
            this.pnlDate.PerformLayout();
            this.pnlReason.ResumeLayout(false);
            this.pnlReason.PerformLayout();
            this.pnlPoints.ResumeLayout(false);
            this.pnlPoints.PerformLayout();
            this.pnlPromo.ResumeLayout(false);
            this.pnlPromo.PerformLayout();
            this.pnlActionType.ResumeLayout(false);
            this.pnlActionType.PerformLayout();
            this.pnlHistory.ResumeLayout(false);
            this.pnlHistory.PerformLayout();
            this.pnlTrigger.ResumeLayout(false);
            this.pnlTrigger.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlCard;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblCustomer;
        private BrewHaven.WinForms.Controls.InputPanel pnlCustomer;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtCustomer;
        private System.Windows.Forms.Label lblTrigger;
        private BrewHaven.WinForms.Controls.InputPanel pnlTrigger;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtTrigger;
        private System.Windows.Forms.Label lblHistory;
        private BrewHaven.WinForms.Controls.InputPanel pnlHistory;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtHistory;
        private System.Windows.Forms.Label lblActionType;
        private BrewHaven.WinForms.Controls.InputPanel pnlActionType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboActionType;
        private System.Windows.Forms.Label lblPromo;
        private BrewHaven.WinForms.Controls.InputPanel pnlPromo;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboPromo;
        private System.Windows.Forms.Label lblPromoHint;
        private System.Windows.Forms.Label lblPoints;
        private BrewHaven.WinForms.Controls.InputPanel pnlPoints;
        private System.Windows.Forms.NumericUpDown numPoints;
        private System.Windows.Forms.Label lblPointsHint;
        private System.Windows.Forms.Label lblReason;
        private BrewHaven.WinForms.Controls.InputPanel pnlReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label lblReasonCount;
        private System.Windows.Forms.Label lblDate;
        private BrewHaven.WinForms.Controls.InputPanel pnlDate;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtDate;
        private System.Windows.Forms.Label lblCreatedBy;
        private BrewHaven.WinForms.Controls.InputPanel pnlCreatedBy;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtCreatedBy;
        private System.Windows.Forms.Panel pnlButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private System.Windows.Forms.Panel pnlGap;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
    }
}
