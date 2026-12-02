#nullable disable
namespace BrewHaven.WinForms.Forms.Subscriptions
{
    partial class SubscriptionDialog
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
            this.flowPrice = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPrice = new System.Windows.Forms.Label();
            this.pnlPrice = new BrewHaven.WinForms.Controls.InputPanel();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.flowStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlStatus = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboStatus = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowStart = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.flowEnd = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.flowTerms = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTerms = new System.Windows.Forms.Label();
            this.pnlTerms = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowName.SuspendLayout();
            this.pnlName.SuspendLayout();
            this.flowPrice.SuspendLayout();
            this.pnlPrice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.flowStatus.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.flowStart.SuspendLayout();
            this.flowEnd.SuspendLayout();
            this.flowTerms.SuspendLayout();
            this.pnlTerms.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.flowName, 0, 0);
            this.tlpFields.Controls.Add(this.flowPrice, 0, 1);
            this.tlpFields.Controls.Add(this.flowStatus, 1, 1);
            this.tlpFields.Controls.Add(this.flowStart, 0, 2);
            this.tlpFields.Controls.Add(this.flowEnd, 1, 2);
            this.tlpFields.Controls.Add(this.flowTerms, 0, 3);
            this.tlpFields.RowCount = 4;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.flowName, 2);
            this.tlpFields.SetColumnSpan(this.flowTerms, 2);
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
            this.lblName.Text = "PLAN NAME *";
            this.lblName.UseMnemonic = false;
            this.lblName.Name = "lblName";
            // 
            // pnlName
            // 
            this.pnlName.Controls.Add(this.txtName);
            this.pnlName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlName.Margin = new System.Windows.Forms.Padding(0);
            this.pnlName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlName.Size = new System.Drawing.Size(638, 36);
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
            // flowPrice
            // 
            this.flowPrice.Controls.Add(this.lblPrice);
            this.flowPrice.Controls.Add(this.pnlPrice);
            this.flowPrice.AutoSize = true;
            this.flowPrice.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowPrice.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPrice.WrapContents = false;
            this.flowPrice.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowPrice.Name = "flowPrice";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPrice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPrice.Text = "MONTHLY PRICE (PHP) *";
            this.lblPrice.UseMnemonic = false;
            this.lblPrice.Name = "lblPrice";
            // 
            // pnlPrice
            // 
            this.pnlPrice.Controls.Add(this.numPrice);
            this.pnlPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPrice.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPrice.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlPrice.Size = new System.Drawing.Size(310, 36);
            this.pnlPrice.Name = "pnlPrice";
            // 
            // numPrice
            // 
            this.numPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numPrice.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            this.numPrice.ThousandsSeparator = true;
            this.numPrice.Name = "numPrice";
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
            this.lblStart.Text = "STARTS *";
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
            this.lblEnd.Text = "ENDS *";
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
            // flowTerms
            // 
            this.flowTerms.Controls.Add(this.lblTerms);
            this.flowTerms.Controls.Add(this.pnlTerms);
            this.flowTerms.AutoSize = true;
            this.flowTerms.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTerms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowTerms.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTerms.WrapContents = false;
            this.flowTerms.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowTerms.Name = "flowTerms";
            // 
            // lblTerms
            // 
            this.lblTerms.AutoSize = true;
            this.lblTerms.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTerms.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTerms.Text = "TERMS & CONDITIONS *";
            this.lblTerms.UseMnemonic = false;
            this.lblTerms.Name = "lblTerms";
            // 
            // pnlTerms
            // 
            this.pnlTerms.Controls.Add(this.txtTerms);
            this.pnlTerms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTerms.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTerms.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlTerms.Size = new System.Drawing.Size(638, 170);
            this.pnlTerms.Name = "pnlTerms";
            // 
            // txtTerms
            // 
            this.txtTerms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTerms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtTerms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtTerms.Multiline = true;
            this.txtTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTerms.AcceptsReturn = true;
            this.txtTerms.Name = "txtTerms";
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
            this.lblTitle.Text = "New subscription plan";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // SubscriptionDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(700, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Create Subscription";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "SubscriptionDialog";
            this.Load += new System.EventHandler(this.SubscriptionDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlTerms.ResumeLayout(false);
            this.pnlTerms.PerformLayout();
            this.flowTerms.ResumeLayout(false);
            this.flowTerms.PerformLayout();
            this.flowEnd.ResumeLayout(false);
            this.flowEnd.PerformLayout();
            this.flowStart.ResumeLayout(false);
            this.flowStart.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.flowStatus.ResumeLayout(false);
            this.flowStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.pnlPrice.ResumeLayout(false);
            this.pnlPrice.PerformLayout();
            this.flowPrice.ResumeLayout(false);
            this.flowPrice.PerformLayout();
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
        private System.Windows.Forms.FlowLayoutPanel flowPrice;
        private System.Windows.Forms.Label lblPrice;
        private BrewHaven.WinForms.Controls.InputPanel pnlPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.FlowLayoutPanel flowStatus;
        private System.Windows.Forms.Label lblStatus;
        private BrewHaven.WinForms.Controls.InputPanel pnlStatus;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboStatus;
        private System.Windows.Forms.FlowLayoutPanel flowStart;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.FlowLayoutPanel flowEnd;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.FlowLayoutPanel flowTerms;
        private System.Windows.Forms.Label lblTerms;
        private BrewHaven.WinForms.Controls.InputPanel pnlTerms;
        private System.Windows.Forms.TextBox txtTerms;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
