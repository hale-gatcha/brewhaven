#nullable disable
namespace BrewHaven.WinForms.Forms.Promotions
{
    partial class PromotionDialog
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
            this.tlpFields = new System.Windows.Forms.TableLayoutPanel();
            this.flowName = new System.Windows.Forms.FlowLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlName = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.flowStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlStatus = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboStatus = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowDiscountType = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDiscountType = new System.Windows.Forms.Label();
            this.pnlDiscountType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboDiscountType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowDiscountValue = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDiscountValue = new System.Windows.Forms.Label();
            this.pnlDiscountValue = new BrewHaven.WinForms.Controls.InputPanel();
            this.numDiscountValue = new System.Windows.Forms.NumericUpDown();
            this.flowPoints = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPoints = new System.Windows.Forms.Label();
            this.pnlPoints = new BrewHaven.WinForms.Controls.InputPanel();
            this.numPoints = new System.Windows.Forms.NumericUpDown();
            this.flowBranch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowStart = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.flowEnd = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.flowDescription = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlDescription = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowName.SuspendLayout();
            this.pnlName.SuspendLayout();
            this.flowStatus.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.flowDiscountType.SuspendLayout();
            this.pnlDiscountType.SuspendLayout();
            this.flowDiscountValue.SuspendLayout();
            this.pnlDiscountValue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountValue)).BeginInit();
            this.flowPoints.SuspendLayout();
            this.pnlPoints.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).BeginInit();
            this.flowBranch.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.flowStart.SuspendLayout();
            this.flowEnd.SuspendLayout();
            this.flowDescription.SuspendLayout();
            this.pnlDescription.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.flowName, 0, 0);
            this.tlpFields.Controls.Add(this.flowStatus, 1, 0);
            this.tlpFields.Controls.Add(this.flowDiscountType, 0, 1);
            this.tlpFields.Controls.Add(this.flowDiscountValue, 1, 1);
            this.tlpFields.Controls.Add(this.flowPoints, 0, 2);
            this.tlpFields.Controls.Add(this.flowBranch, 1, 2);
            this.tlpFields.Controls.Add(this.flowStart, 0, 3);
            this.tlpFields.Controls.Add(this.flowEnd, 1, 3);
            this.tlpFields.Controls.Add(this.flowDescription, 0, 4);
            this.tlpFields.Controls.Add(this.lblNote, 0, 5);
            this.tlpFields.RowCount = 6;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.flowDescription, 2);
            this.tlpFields.SetColumnSpan(this.lblNote, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
            // 
            // flowName
            // 
            this.flowName.Controls.Add(this.lblName);
            this.flowName.Controls.Add(this.pnlName);
            this.flowName.AutoSize = true;
            this.flowName.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowName.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowName.WrapContents = false;
            this.flowName.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowName.Name = "flowName";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblName.Text = "PROMO NAME *";
            this.lblName.UseMnemonic = false;
            this.lblName.Name = "lblName";
            // 
            // pnlName
            // 
            this.pnlName.Controls.Add(this.txtName);
            this.pnlName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlName.Margin = new System.Windows.Forms.Padding(0);
            this.pnlName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlName.Size = new System.Drawing.Size(310, 36);
            this.pnlName.Name = "pnlName";
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            // 
            // flowStatus
            // 
            this.flowStatus.Controls.Add(this.lblStatus);
            this.flowStatus.Controls.Add(this.pnlStatus);
            this.flowStatus.AutoSize = true;
            this.flowStatus.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowStatus.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowStatus.WrapContents = false;
            this.flowStatus.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowStatus.Name = "flowStatus";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblStatus.Text = "STATUS *";
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Name = "lblStatus";
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.cboStatus);
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlStatus.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStatus.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlStatus.Size = new System.Drawing.Size(310, 38);
            this.pnlStatus.Name = "pnlStatus";
            // 
            // cboStatus
            // 
            this.cboStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            this.cboStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboStatus.ItemHeight = 24;
            this.cboStatus.Name = "cboStatus";
            // 
            // flowDiscountType
            // 
            this.flowDiscountType.Controls.Add(this.lblDiscountType);
            this.flowDiscountType.Controls.Add(this.pnlDiscountType);
            this.flowDiscountType.AutoSize = true;
            this.flowDiscountType.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowDiscountType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowDiscountType.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDiscountType.WrapContents = false;
            this.flowDiscountType.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowDiscountType.Name = "flowDiscountType";
            // 
            // lblDiscountType
            // 
            this.lblDiscountType.AutoSize = true;
            this.lblDiscountType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDiscountType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDiscountType.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDiscountType.Text = "DISCOUNT TYPE *";
            this.lblDiscountType.UseMnemonic = false;
            this.lblDiscountType.Name = "lblDiscountType";
            // 
            // pnlDiscountType
            // 
            this.pnlDiscountType.Controls.Add(this.cboDiscountType);
            this.pnlDiscountType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlDiscountType.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDiscountType.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlDiscountType.Size = new System.Drawing.Size(310, 38);
            this.pnlDiscountType.Name = "pnlDiscountType";
            // 
            // cboDiscountType
            // 
            this.cboDiscountType.Items.AddRange(new object[] { "Percentage", "Fixed Amount" });
            this.cboDiscountType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboDiscountType.ItemHeight = 24;
            this.cboDiscountType.Name = "cboDiscountType";
            // 
            // flowDiscountValue
            // 
            this.flowDiscountValue.Controls.Add(this.lblDiscountValue);
            this.flowDiscountValue.Controls.Add(this.pnlDiscountValue);
            this.flowDiscountValue.AutoSize = true;
            this.flowDiscountValue.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowDiscountValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowDiscountValue.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDiscountValue.WrapContents = false;
            this.flowDiscountValue.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowDiscountValue.Name = "flowDiscountValue";
            // 
            // lblDiscountValue
            // 
            this.lblDiscountValue.AutoSize = true;
            this.lblDiscountValue.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDiscountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDiscountValue.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDiscountValue.Text = "DISCOUNT VALUE * (% OR PHP)";
            this.lblDiscountValue.UseMnemonic = false;
            this.lblDiscountValue.Name = "lblDiscountValue";
            // 
            // pnlDiscountValue
            // 
            this.pnlDiscountValue.Controls.Add(this.numDiscountValue);
            this.pnlDiscountValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlDiscountValue.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDiscountValue.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlDiscountValue.Size = new System.Drawing.Size(310, 36);
            this.pnlDiscountValue.Name = "pnlDiscountValue";
            // 
            // numDiscountValue
            // 
            this.numDiscountValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numDiscountValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numDiscountValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numDiscountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numDiscountValue.DecimalPlaces = 2;
            this.numDiscountValue.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numDiscountValue.ThousandsSeparator = true;
            this.numDiscountValue.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.numDiscountValue.Name = "numDiscountValue";
            // 
            // flowPoints
            // 
            this.flowPoints.Controls.Add(this.lblPoints);
            this.flowPoints.Controls.Add(this.pnlPoints);
            this.flowPoints.AutoSize = true;
            this.flowPoints.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowPoints.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPoints.WrapContents = false;
            this.flowPoints.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowPoints.Name = "flowPoints";
            // 
            // lblPoints
            // 
            this.lblPoints.AutoSize = true;
            this.lblPoints.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPoints.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPoints.Text = "POINTS REQUIRED (0 = NONE)";
            this.lblPoints.UseMnemonic = false;
            this.lblPoints.Name = "lblPoints";
            // 
            // pnlPoints
            // 
            this.pnlPoints.Controls.Add(this.numPoints);
            this.pnlPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPoints.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPoints.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlPoints.Size = new System.Drawing.Size(310, 36);
            this.pnlPoints.Name = "pnlPoints";
            // 
            // numPoints
            // 
            this.numPoints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numPoints.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPoints.ThousandsSeparator = true;
            this.numPoints.Name = "numPoints";
            // 
            // flowBranch
            // 
            this.flowBranch.Controls.Add(this.lblBranch);
            this.flowBranch.Controls.Add(this.pnlBranch);
            this.flowBranch.AutoSize = true;
            this.flowBranch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowBranch.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowBranch.WrapContents = false;
            this.flowBranch.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowBranch.Name = "flowBranch";
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblBranch.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblBranch.Text = "APPLICABLE BRANCH *";
            this.lblBranch.UseMnemonic = false;
            this.lblBranch.Name = "lblBranch";
            // 
            // pnlBranch
            // 
            this.pnlBranch.Controls.Add(this.cboBranch);
            this.pnlBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlBranch.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBranch.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlBranch.Size = new System.Drawing.Size(310, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.ItemHeight = 24;
            this.cboBranch.Name = "cboBranch";
            // 
            // flowStart
            // 
            this.flowStart.Controls.Add(this.lblStart);
            this.flowStart.Controls.Add(this.dtpStart);
            this.flowStart.AutoSize = true;
            this.flowStart.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowStart.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowStart.WrapContents = false;
            this.flowStart.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowStart.Name = "flowStart";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblStart.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblStart.Text = "START DATE *";
            this.lblStart.UseMnemonic = false;
            this.lblStart.Name = "lblStart";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "MMM d, yyyy";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Margin = new System.Windows.Forms.Padding(0);
            this.dtpStart.Size = new System.Drawing.Size(310, 27);
            this.dtpStart.Name = "dtpStart";
            // 
            // flowEnd
            // 
            this.flowEnd.Controls.Add(this.lblEnd);
            this.flowEnd.Controls.Add(this.dtpEnd);
            this.flowEnd.AutoSize = true;
            this.flowEnd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowEnd.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowEnd.WrapContents = false;
            this.flowEnd.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowEnd.Name = "flowEnd";
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblEnd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblEnd.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblEnd.Text = "END DATE *";
            this.lblEnd.UseMnemonic = false;
            this.lblEnd.Name = "lblEnd";
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "MMM d, yyyy";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Margin = new System.Windows.Forms.Padding(0);
            this.dtpEnd.Size = new System.Drawing.Size(310, 27);
            this.dtpEnd.Name = "dtpEnd";
            // 
            // flowDescription
            // 
            this.flowDescription.Controls.Add(this.lblDescription);
            this.flowDescription.Controls.Add(this.pnlDescription);
            this.flowDescription.AutoSize = true;
            this.flowDescription.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowDescription.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDescription.WrapContents = false;
            this.flowDescription.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowDescription.Name = "flowDescription";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDescription.Text = "DESCRIPTION";
            this.lblDescription.UseMnemonic = false;
            this.lblDescription.Name = "lblDescription";
            // 
            // pnlDescription
            // 
            this.pnlDescription.Controls.Add(this.txtDescription);
            this.pnlDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlDescription.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDescription.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlDescription.Size = new System.Drawing.Size(638, 80);
            this.pnlDescription.Name = "pnlDescription";
            // 
            // txtDescription
            // 
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.AcceptsReturn = true;
            this.txtDescription.MaxLength = 500;
            this.txtDescription.Name = "txtDescription";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblNote.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblNote.Text = "Promos with 0 points are applied to orders at Place Order / Payment. Promos that cost points are redeemed with loyalty points.";
            this.lblNote.UseMnemonic = false;
            this.lblNote.Name = "lblNote";
            // 
            // flowButtons
            // 
            this.flowButtons.Controls.Add(this.btnSave);
            this.flowButtons.Controls.Add(this.btnCancel);
            this.flowButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flowButtons.Size = new System.Drawing.Size(644, 46);
            this.flowButtons.Name = "flowButtons";
            // 
            // btnSave
            // 
            this.btnSave.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.Text = "Save";
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancel.Size = new System.Drawing.Size(100, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Ghost;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Name = "btnCancel";
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTitle.Size = new System.Drawing.Size(644, 44);
            this.lblTitle.Text = "New promotion";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // PromotionDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(716, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Create Promotion";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "PromotionDialog";
            this.Load += new System.EventHandler(this.PromotionDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlDescription.ResumeLayout(false);
            this.pnlDescription.PerformLayout();
            this.flowDescription.ResumeLayout(false);
            this.flowDescription.PerformLayout();
            this.flowEnd.ResumeLayout(false);
            this.flowEnd.PerformLayout();
            this.flowStart.ResumeLayout(false);
            this.flowStart.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowBranch.ResumeLayout(false);
            this.flowBranch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPoints)).EndInit();
            this.pnlPoints.ResumeLayout(false);
            this.pnlPoints.PerformLayout();
            this.flowPoints.ResumeLayout(false);
            this.flowPoints.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountValue)).EndInit();
            this.pnlDiscountValue.ResumeLayout(false);
            this.pnlDiscountValue.PerformLayout();
            this.flowDiscountValue.ResumeLayout(false);
            this.flowDiscountValue.PerformLayout();
            this.pnlDiscountType.ResumeLayout(false);
            this.pnlDiscountType.PerformLayout();
            this.flowDiscountType.ResumeLayout(false);
            this.flowDiscountType.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.flowStatus.ResumeLayout(false);
            this.flowStatus.PerformLayout();
            this.pnlName.ResumeLayout(false);
            this.pnlName.PerformLayout();
            this.flowName.ResumeLayout(false);
            this.flowName.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.FlowLayoutPanel flowName;
        private System.Windows.Forms.Label lblName;
        private BrewHaven.WinForms.Controls.InputPanel pnlName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.FlowLayoutPanel flowStatus;
        private System.Windows.Forms.Label lblStatus;
        private BrewHaven.WinForms.Controls.InputPanel pnlStatus;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboStatus;
        private System.Windows.Forms.FlowLayoutPanel flowDiscountType;
        private System.Windows.Forms.Label lblDiscountType;
        private BrewHaven.WinForms.Controls.InputPanel pnlDiscountType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboDiscountType;
        private System.Windows.Forms.FlowLayoutPanel flowDiscountValue;
        private System.Windows.Forms.Label lblDiscountValue;
        private BrewHaven.WinForms.Controls.InputPanel pnlDiscountValue;
        private System.Windows.Forms.NumericUpDown numDiscountValue;
        private System.Windows.Forms.FlowLayoutPanel flowPoints;
        private System.Windows.Forms.Label lblPoints;
        private BrewHaven.WinForms.Controls.InputPanel pnlPoints;
        private System.Windows.Forms.NumericUpDown numPoints;
        private System.Windows.Forms.FlowLayoutPanel flowBranch;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.FlowLayoutPanel flowStart;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.FlowLayoutPanel flowEnd;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.FlowLayoutPanel flowDescription;
        private System.Windows.Forms.Label lblDescription;
        private BrewHaven.WinForms.Controls.InputPanel pnlDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
