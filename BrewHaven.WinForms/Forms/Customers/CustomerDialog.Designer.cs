#nullable disable
namespace BrewHaven.WinForms.Forms.Customers
{
    partial class CustomerDialog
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
            this.lblCode = new System.Windows.Forms.Label();
            this.flowFullName = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFullName = new System.Windows.Forms.Label();
            this.pnlFullName = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.flowContact = new System.Windows.Forms.FlowLayoutPanel();
            this.lblContact = new System.Windows.Forms.Label();
            this.pnlContact = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.flowEmail = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmail = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.flowBirthdate = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBirthdate = new System.Windows.Forms.Label();
            this.dtpBirthdate = new System.Windows.Forms.DateTimePicker();
            this.flowNotes = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNotes = new System.Windows.Forms.Label();
            this.pnlNotes = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowFullName.SuspendLayout();
            this.pnlFullName.SuspendLayout();
            this.flowContact.SuspendLayout();
            this.pnlContact.SuspendLayout();
            this.flowEmail.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            this.flowBirthdate.SuspendLayout();
            this.flowNotes.SuspendLayout();
            this.pnlNotes.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.lblCode, 0, 0);
            this.tlpFields.Controls.Add(this.flowFullName, 0, 1);
            this.tlpFields.Controls.Add(this.flowContact, 1, 1);
            this.tlpFields.Controls.Add(this.flowEmail, 0, 2);
            this.tlpFields.Controls.Add(this.flowBirthdate, 1, 2);
            this.tlpFields.Controls.Add(this.flowNotes, 0, 3);
            this.tlpFields.RowCount = 4;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.lblCode, 2);
            this.tlpFields.SetColumnSpan(this.flowNotes, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCode.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblCode.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblCode.Text = "A customer code is generated automatically. Loyalty points start at 0.";
            this.lblCode.UseMnemonic = false;
            this.lblCode.Name = "lblCode";
            // 
            // flowFullName
            // 
            this.flowFullName.Controls.Add(this.lblFullName);
            this.flowFullName.Controls.Add(this.pnlFullName);
            this.flowFullName.AutoSize = true;
            this.flowFullName.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowFullName.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowFullName.WrapContents = false;
            this.flowFullName.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowFullName.Name = "flowFullName";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblFullName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblFullName.Text = "FULL NAME *";
            this.lblFullName.UseMnemonic = false;
            this.lblFullName.Name = "lblFullName";
            // 
            // pnlFullName
            // 
            this.pnlFullName.Controls.Add(this.txtFullName);
            this.pnlFullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlFullName.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFullName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlFullName.Size = new System.Drawing.Size(310, 36);
            this.pnlFullName.Name = "pnlFullName";
            // 
            // txtFullName
            // 
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Name = "txtFullName";
            // 
            // flowContact
            // 
            this.flowContact.Controls.Add(this.lblContact);
            this.flowContact.Controls.Add(this.pnlContact);
            this.flowContact.AutoSize = true;
            this.flowContact.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowContact.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowContact.WrapContents = false;
            this.flowContact.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowContact.Name = "flowContact";
            // 
            // lblContact
            // 
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblContact.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblContact.Text = "CONTACT NUMBER *";
            this.lblContact.UseMnemonic = false;
            this.lblContact.Name = "lblContact";
            // 
            // pnlContact
            // 
            this.pnlContact.Controls.Add(this.txtContact);
            this.pnlContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlContact.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContact.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlContact.Size = new System.Drawing.Size(310, 36);
            this.pnlContact.Name = "pnlContact";
            // 
            // txtContact
            // 
            this.txtContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtContact.MaxLength = 11;
            this.txtContact.PlaceholderText = "09XXXXXXXXX";
            this.txtContact.Name = "txtContact";
            this.txtContact.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DigitsOnly_KeyPress);
            // 
            // flowEmail
            // 
            this.flowEmail.Controls.Add(this.lblEmail);
            this.flowEmail.Controls.Add(this.pnlEmail);
            this.flowEmail.AutoSize = true;
            this.flowEmail.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowEmail.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowEmail.WrapContents = false;
            this.flowEmail.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowEmail.Name = "flowEmail";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblEmail.Text = "EMAIL";
            this.lblEmail.UseMnemonic = false;
            this.lblEmail.Name = "lblEmail";
            // 
            // pnlEmail
            // 
            this.pnlEmail.Controls.Add(this.txtEmail);
            this.pnlEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlEmail.Margin = new System.Windows.Forms.Padding(0);
            this.pnlEmail.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlEmail.Size = new System.Drawing.Size(310, 36);
            this.pnlEmail.Name = "pnlEmail";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtEmail.MaxLength = 254;
            this.txtEmail.PlaceholderText = "optional";
            this.txtEmail.Name = "txtEmail";
            // 
            // flowBirthdate
            // 
            this.flowBirthdate.Controls.Add(this.lblBirthdate);
            this.flowBirthdate.Controls.Add(this.dtpBirthdate);
            this.flowBirthdate.AutoSize = true;
            this.flowBirthdate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowBirthdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowBirthdate.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowBirthdate.WrapContents = false;
            this.flowBirthdate.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowBirthdate.Name = "flowBirthdate";
            // 
            // lblBirthdate
            // 
            this.lblBirthdate.AutoSize = true;
            this.lblBirthdate.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblBirthdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblBirthdate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblBirthdate.Text = "BIRTHDATE (TICK TO SET)";
            this.lblBirthdate.UseMnemonic = false;
            this.lblBirthdate.Name = "lblBirthdate";
            // 
            // dtpBirthdate
            // 
            this.dtpBirthdate.CustomFormat = "MMM d, yyyy";
            this.dtpBirthdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirthdate.Margin = new System.Windows.Forms.Padding(0);
            this.dtpBirthdate.Size = new System.Drawing.Size(310, 27);
            this.dtpBirthdate.ShowCheckBox = true;
            this.dtpBirthdate.Checked = false;
            this.dtpBirthdate.Name = "dtpBirthdate";
            // 
            // flowNotes
            // 
            this.flowNotes.Controls.Add(this.lblNotes);
            this.flowNotes.Controls.Add(this.pnlNotes);
            this.flowNotes.AutoSize = true;
            this.flowNotes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowNotes.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNotes.WrapContents = false;
            this.flowNotes.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowNotes.Name = "flowNotes";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblNotes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNotes.Text = "PREFERENCES / NOTES";
            this.lblNotes.UseMnemonic = false;
            this.lblNotes.Name = "lblNotes";
            // 
            // pnlNotes
            // 
            this.pnlNotes.Controls.Add(this.txtNotes);
            this.pnlNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlNotes.Margin = new System.Windows.Forms.Padding(0);
            this.pnlNotes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlNotes.Size = new System.Drawing.Size(638, 90);
            this.pnlNotes.Name = "pnlNotes";
            // 
            // txtNotes
            // 
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.AcceptsReturn = true;
            this.txtNotes.MaxLength = 500;
            this.txtNotes.Name = "txtNotes";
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
            this.btnSave.Text = "Register";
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
            this.lblTitle.Text = "Register walk-in customer";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // CustomerDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(716, 450);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Register Customer";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "CustomerDialog";
            this.Load += new System.EventHandler(this.CustomerDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlNotes.ResumeLayout(false);
            this.pnlNotes.PerformLayout();
            this.flowNotes.ResumeLayout(false);
            this.flowNotes.PerformLayout();
            this.flowBirthdate.ResumeLayout(false);
            this.flowBirthdate.PerformLayout();
            this.pnlEmail.ResumeLayout(false);
            this.pnlEmail.PerformLayout();
            this.flowEmail.ResumeLayout(false);
            this.flowEmail.PerformLayout();
            this.pnlContact.ResumeLayout(false);
            this.pnlContact.PerformLayout();
            this.flowContact.ResumeLayout(false);
            this.flowContact.PerformLayout();
            this.pnlFullName.ResumeLayout(false);
            this.pnlFullName.PerformLayout();
            this.flowFullName.ResumeLayout(false);
            this.flowFullName.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.FlowLayoutPanel flowFullName;
        private System.Windows.Forms.Label lblFullName;
        private BrewHaven.WinForms.Controls.InputPanel pnlFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.FlowLayoutPanel flowContact;
        private System.Windows.Forms.Label lblContact;
        private BrewHaven.WinForms.Controls.InputPanel pnlContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.FlowLayoutPanel flowEmail;
        private System.Windows.Forms.Label lblEmail;
        private BrewHaven.WinForms.Controls.InputPanel pnlEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.FlowLayoutPanel flowBirthdate;
        private System.Windows.Forms.Label lblBirthdate;
        private System.Windows.Forms.DateTimePicker dtpBirthdate;
        private System.Windows.Forms.FlowLayoutPanel flowNotes;
        private System.Windows.Forms.Label lblNotes;
        private BrewHaven.WinForms.Controls.InputPanel pnlNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
