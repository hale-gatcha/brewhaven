#nullable disable
namespace BrewHaven.WinForms.Forms.Inventory
{
    partial class StockMovementDialog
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
            this.lblOnHand = new System.Windows.Forms.Label();
            this.flowQuantity = new System.Windows.Forms.FlowLayoutPanel();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.pnlQuantity = new BrewHaven.WinForms.Controls.InputPanel();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.flowDate = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.flowReason = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReason = new System.Windows.Forms.Label();
            this.pnlReason = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowQuantity.SuspendLayout();
            this.pnlQuantity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.flowDate.SuspendLayout();
            this.flowReason.SuspendLayout();
            this.pnlReason.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.lblOnHand, 0, 0);
            this.tlpFields.Controls.Add(this.flowQuantity, 0, 1);
            this.tlpFields.Controls.Add(this.flowDate, 1, 1);
            this.tlpFields.Controls.Add(this.flowReason, 0, 2);
            this.tlpFields.RowCount = 3;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.lblOnHand, 2);
            this.tlpFields.SetColumnSpan(this.flowReason, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
            // 
            // lblOnHand
            // 
            this.lblOnHand.AutoSize = true;
            this.lblOnHand.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOnHand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblOnHand.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblOnHand.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblOnHand.Text = "On hand: 0";
            this.lblOnHand.UseMnemonic = false;
            this.lblOnHand.Name = "lblOnHand";
            // 
            // flowQuantity
            // 
            this.flowQuantity.Controls.Add(this.lblQuantity);
            this.flowQuantity.Controls.Add(this.pnlQuantity);
            this.flowQuantity.AutoSize = true;
            this.flowQuantity.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowQuantity.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowQuantity.WrapContents = false;
            this.flowQuantity.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowQuantity.Name = "flowQuantity";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblQuantity.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblQuantity.Text = "QUANTITY *";
            this.lblQuantity.UseMnemonic = false;
            this.lblQuantity.Name = "lblQuantity";
            // 
            // pnlQuantity
            // 
            this.pnlQuantity.Controls.Add(this.numQuantity);
            this.pnlQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.pnlQuantity.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlQuantity.Size = new System.Drawing.Size(310, 36);
            this.pnlQuantity.Name = "pnlQuantity";
            // 
            // numQuantity
            // 
            this.numQuantity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.ThousandsSeparator = true;
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Name = "numQuantity";
            // 
            // flowDate
            // 
            this.flowDate.Controls.Add(this.lblDate);
            this.flowDate.Controls.Add(this.dtpDate);
            this.flowDate.AutoSize = true;
            this.flowDate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowDate.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDate.WrapContents = false;
            this.flowDate.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowDate.Name = "flowDate";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDate.Text = "DATE *";
            this.lblDate.UseMnemonic = false;
            this.lblDate.Name = "lblDate";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "MMM d, yyyy";
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Margin = new System.Windows.Forms.Padding(0);
            this.dtpDate.Size = new System.Drawing.Size(310, 27);
            this.dtpDate.Name = "dtpDate";
            // 
            // flowReason
            // 
            this.flowReason.Controls.Add(this.lblReason);
            this.flowReason.Controls.Add(this.pnlReason);
            this.flowReason.AutoSize = true;
            this.flowReason.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowReason.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowReason.WrapContents = false;
            this.flowReason.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowReason.Name = "flowReason";
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReason.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblReason.Text = "REASON *";
            this.lblReason.UseMnemonic = false;
            this.lblReason.Name = "lblReason";
            // 
            // pnlReason
            // 
            this.pnlReason.Controls.Add(this.txtReason);
            this.pnlReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlReason.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReason.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlReason.Size = new System.Drawing.Size(638, 36);
            this.pnlReason.Name = "pnlReason";
            // 
            // txtReason
            // 
            this.txtReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtReason.MaxLength = 200;
            this.txtReason.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtReason.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtReason.Name = "txtReason";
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
            this.btnSave.Text = "Add Stock";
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
            this.lblTitle.Text = "Stock in";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // StockMovementDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(716, 310);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Stock In";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "StockMovementDialog";
            this.Load += new System.EventHandler(this.StockMovementDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlReason.ResumeLayout(false);
            this.pnlReason.PerformLayout();
            this.flowReason.ResumeLayout(false);
            this.flowReason.PerformLayout();
            this.flowDate.ResumeLayout(false);
            this.flowDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.pnlQuantity.ResumeLayout(false);
            this.pnlQuantity.PerformLayout();
            this.flowQuantity.ResumeLayout(false);
            this.flowQuantity.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblOnHand;
        private System.Windows.Forms.FlowLayoutPanel flowQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private BrewHaven.WinForms.Controls.InputPanel pnlQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.FlowLayoutPanel flowDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.FlowLayoutPanel flowReason;
        private System.Windows.Forms.Label lblReason;
        private BrewHaven.WinForms.Controls.InputPanel pnlReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
