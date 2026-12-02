#nullable disable
namespace BrewHaven.WinForms.Forms.Branches
{
    partial class BranchDialog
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
            this.txtBranchName = new System.Windows.Forms.TextBox();
            this.flowContact = new System.Windows.Forms.FlowLayoutPanel();
            this.lblContact = new System.Windows.Forms.Label();
            this.pnlContact = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.flowAddress = new System.Windows.Forms.FlowLayoutPanel();
            this.lblAddress = new System.Windows.Forms.Label();
            this.pnlAddress = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.flowManager = new System.Windows.Forms.FlowLayoutPanel();
            this.lblManager = new System.Windows.Forms.Label();
            this.pnlManager = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboManager = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlStatus = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboStatus = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowName.SuspendLayout();
            this.pnlName.SuspendLayout();
            this.flowContact.SuspendLayout();
            this.pnlContact.SuspendLayout();
            this.flowAddress.SuspendLayout();
            this.pnlAddress.SuspendLayout();
            this.flowManager.SuspendLayout();
            this.pnlManager.SuspendLayout();
            this.flowStatus.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.flowName, 0, 0);
            this.tlpFields.Controls.Add(this.flowContact, 1, 0);
            this.tlpFields.Controls.Add(this.flowAddress, 0, 1);
            this.tlpFields.Controls.Add(this.flowManager, 0, 2);
            this.tlpFields.Controls.Add(this.flowStatus, 1, 2);
            this.tlpFields.RowCount = 4;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.flowAddress, 2);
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
            this.lblName.Text = "BRANCH NAME *";
            this.lblName.UseMnemonic = false;
            this.lblName.Name = "lblName";
            // 
            // pnlName
            // 
            this.pnlName.Controls.Add(this.txtBranchName);
            this.pnlName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlName.Margin = new System.Windows.Forms.Padding(0);
            this.pnlName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlName.Size = new System.Drawing.Size(310, 36);
            this.pnlName.Name = "pnlName";
            // 
            // txtBranchName
            // 
            this.txtBranchName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBranchName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBranchName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtBranchName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtBranchName.MaxLength = 100;
            this.txtBranchName.Name = "txtBranchName";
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
            this.lblContact.Text = "CONTACT NUMBER";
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
            // flowAddress
            // 
            this.flowAddress.Controls.Add(this.lblAddress);
            this.flowAddress.Controls.Add(this.pnlAddress);
            this.flowAddress.AutoSize = true;
            this.flowAddress.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowAddress.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowAddress.WrapContents = false;
            this.flowAddress.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowAddress.Name = "flowAddress";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblAddress.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblAddress.Text = "ADDRESS";
            this.lblAddress.UseMnemonic = false;
            this.lblAddress.Name = "lblAddress";
            // 
            // pnlAddress
            // 
            this.pnlAddress.Controls.Add(this.txtAddress);
            this.pnlAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlAddress.Margin = new System.Windows.Forms.Padding(0);
            this.pnlAddress.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlAddress.Size = new System.Drawing.Size(638, 36);
            this.pnlAddress.Name = "pnlAddress";
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtAddress.MaxLength = 255;
            this.txtAddress.Name = "txtAddress";
            // 
            // flowManager
            // 
            this.flowManager.Controls.Add(this.lblManager);
            this.flowManager.Controls.Add(this.pnlManager);
            this.flowManager.AutoSize = true;
            this.flowManager.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowManager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowManager.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowManager.WrapContents = false;
            this.flowManager.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowManager.Name = "flowManager";
            // 
            // lblManager
            // 
            this.lblManager.AutoSize = true;
            this.lblManager.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblManager.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblManager.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblManager.Text = "BRANCH MANAGER";
            this.lblManager.UseMnemonic = false;
            this.lblManager.Name = "lblManager";
            // 
            // pnlManager
            // 
            this.pnlManager.Controls.Add(this.cboManager);
            this.pnlManager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlManager.Margin = new System.Windows.Forms.Padding(0);
            this.pnlManager.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlManager.Size = new System.Drawing.Size(310, 38);
            this.pnlManager.Name = "pnlManager";
            // 
            // cboManager
            // 
            this.cboManager.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboManager.ItemHeight = 24;
            this.cboManager.Name = "cboManager";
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
            this.lblTitle.Text = "New branch";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // BranchDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(700, 400);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Create Branch";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "BranchDialog";
            this.Load += new System.EventHandler(this.BranchDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.flowStatus.ResumeLayout(false);
            this.flowStatus.PerformLayout();
            this.pnlManager.ResumeLayout(false);
            this.pnlManager.PerformLayout();
            this.flowManager.ResumeLayout(false);
            this.flowManager.PerformLayout();
            this.pnlAddress.ResumeLayout(false);
            this.pnlAddress.PerformLayout();
            this.flowAddress.ResumeLayout(false);
            this.flowAddress.PerformLayout();
            this.pnlContact.ResumeLayout(false);
            this.pnlContact.PerformLayout();
            this.flowContact.ResumeLayout(false);
            this.flowContact.PerformLayout();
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
        private System.Windows.Forms.TextBox txtBranchName;
        private System.Windows.Forms.FlowLayoutPanel flowContact;
        private System.Windows.Forms.Label lblContact;
        private BrewHaven.WinForms.Controls.InputPanel pnlContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.FlowLayoutPanel flowAddress;
        private System.Windows.Forms.Label lblAddress;
        private BrewHaven.WinForms.Controls.InputPanel pnlAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.FlowLayoutPanel flowManager;
        private System.Windows.Forms.Label lblManager;
        private BrewHaven.WinForms.Controls.InputPanel pnlManager;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboManager;
        private System.Windows.Forms.FlowLayoutPanel flowStatus;
        private System.Windows.Forms.Label lblStatus;
        private BrewHaven.WinForms.Controls.InputPanel pnlStatus;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboStatus;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
