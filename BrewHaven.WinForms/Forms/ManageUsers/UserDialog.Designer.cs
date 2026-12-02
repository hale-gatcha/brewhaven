#nullable disable
namespace BrewHaven.WinForms.Forms.ManageUsers
{
    partial class UserDialog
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
            this.flowFullName = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFullName = new System.Windows.Forms.Label();
            this.pnlFullName = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.flowUsername = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.pnlUsername = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.flowEmail = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmail = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.flowContact = new System.Windows.Forms.FlowLayoutPanel();
            this.lblContact = new System.Windows.Forms.Label();
            this.pnlContact = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.flowRole = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRole = new System.Windows.Forms.Label();
            this.pnlRole = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboRole = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowBranch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowPassword = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlPassword = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.flowStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlStatus = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboStatus = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowFullName.SuspendLayout();
            this.pnlFullName.SuspendLayout();
            this.flowUsername.SuspendLayout();
            this.pnlUsername.SuspendLayout();
            this.flowEmail.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            this.flowContact.SuspendLayout();
            this.pnlContact.SuspendLayout();
            this.flowRole.SuspendLayout();
            this.pnlRole.SuspendLayout();
            this.flowBranch.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.flowPassword.SuspendLayout();
            this.pnlPassword.SuspendLayout();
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
            this.tlpFields.Controls.Add(this.flowFullName, 0, 0);
            this.tlpFields.Controls.Add(this.flowUsername, 1, 0);
            this.tlpFields.Controls.Add(this.flowEmail, 0, 1);
            this.tlpFields.Controls.Add(this.flowContact, 1, 1);
            this.tlpFields.Controls.Add(this.flowRole, 0, 2);
            this.tlpFields.Controls.Add(this.flowBranch, 1, 2);
            this.tlpFields.Controls.Add(this.flowPassword, 0, 3);
            this.tlpFields.Controls.Add(this.flowStatus, 1, 3);
            this.tlpFields.Controls.Add(this.lblPasswordHint, 0, 4);
            this.tlpFields.RowCount = 5;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.lblPasswordHint, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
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
            // flowUsername
            // 
            this.flowUsername.Controls.Add(this.lblUsername);
            this.flowUsername.Controls.Add(this.pnlUsername);
            this.flowUsername.AutoSize = true;
            this.flowUsername.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowUsername.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowUsername.WrapContents = false;
            this.flowUsername.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowUsername.Name = "flowUsername";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblUsername.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblUsername.Text = "USERNAME *";
            this.lblUsername.UseMnemonic = false;
            this.lblUsername.Name = "lblUsername";
            // 
            // pnlUsername
            // 
            this.pnlUsername.Controls.Add(this.txtUsername);
            this.pnlUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlUsername.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUsername.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlUsername.Size = new System.Drawing.Size(310, 36);
            this.pnlUsername.Name = "pnlUsername";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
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
            this.lblEmail.Text = "EMAIL *";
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
            this.txtEmail.Name = "txtEmail";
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
            // flowRole
            // 
            this.flowRole.Controls.Add(this.lblRole);
            this.flowRole.Controls.Add(this.pnlRole);
            this.flowRole.AutoSize = true;
            this.flowRole.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowRole.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRole.WrapContents = false;
            this.flowRole.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowRole.Name = "flowRole";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRole.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRole.Text = "ROLE *";
            this.lblRole.UseMnemonic = false;
            this.lblRole.Name = "lblRole";
            // 
            // pnlRole
            // 
            this.pnlRole.Controls.Add(this.cboRole);
            this.pnlRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRole.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRole.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlRole.Size = new System.Drawing.Size(310, 38);
            this.pnlRole.Name = "pnlRole";
            // 
            // cboRole
            // 
            this.cboRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboRole.ItemHeight = 24;
            this.cboRole.Name = "cboRole";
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
            this.lblBranch.Text = "BRANCH";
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
            // flowPassword
            // 
            this.flowPassword.Controls.Add(this.lblPassword);
            this.flowPassword.Controls.Add(this.pnlPassword);
            this.flowPassword.AutoSize = true;
            this.flowPassword.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowPassword.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPassword.WrapContents = false;
            this.flowPassword.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowPassword.Name = "flowPassword";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPassword.Text = "PASSWORD *";
            this.lblPassword.UseMnemonic = false;
            this.lblPassword.Name = "lblPassword";
            // 
            // pnlPassword
            // 
            this.pnlPassword.Controls.Add(this.txtPassword);
            this.pnlPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPassword.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPassword.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlPassword.Size = new System.Drawing.Size(310, 36);
            this.pnlPassword.Name = "pnlPassword";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtPassword.MaxLength = 128;
            this.txtPassword.PasswordChar = '•';
            this.txtPassword.Name = "txtPassword";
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
            // lblPasswordHint
            // 
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPasswordHint.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblPasswordHint.Text = "Password must be at least 6 characters.";
            this.lblPasswordHint.UseMnemonic = false;
            this.lblPasswordHint.Name = "lblPasswordHint";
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
            this.lblTitle.Text = "New user account";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // UserDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Add User";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "UserDialog";
            this.Load += new System.EventHandler(this.UserDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.flowStatus.ResumeLayout(false);
            this.flowStatus.PerformLayout();
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.flowPassword.ResumeLayout(false);
            this.flowPassword.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowBranch.ResumeLayout(false);
            this.flowBranch.PerformLayout();
            this.pnlRole.ResumeLayout(false);
            this.pnlRole.PerformLayout();
            this.flowRole.ResumeLayout(false);
            this.flowRole.PerformLayout();
            this.pnlContact.ResumeLayout(false);
            this.pnlContact.PerformLayout();
            this.flowContact.ResumeLayout(false);
            this.flowContact.PerformLayout();
            this.pnlEmail.ResumeLayout(false);
            this.pnlEmail.PerformLayout();
            this.flowEmail.ResumeLayout(false);
            this.flowEmail.PerformLayout();
            this.pnlUsername.ResumeLayout(false);
            this.pnlUsername.PerformLayout();
            this.flowUsername.ResumeLayout(false);
            this.flowUsername.PerformLayout();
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
        private System.Windows.Forms.FlowLayoutPanel flowFullName;
        private System.Windows.Forms.Label lblFullName;
        private BrewHaven.WinForms.Controls.InputPanel pnlFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.FlowLayoutPanel flowUsername;
        private System.Windows.Forms.Label lblUsername;
        private BrewHaven.WinForms.Controls.InputPanel pnlUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.FlowLayoutPanel flowEmail;
        private System.Windows.Forms.Label lblEmail;
        private BrewHaven.WinForms.Controls.InputPanel pnlEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.FlowLayoutPanel flowContact;
        private System.Windows.Forms.Label lblContact;
        private BrewHaven.WinForms.Controls.InputPanel pnlContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.FlowLayoutPanel flowRole;
        private System.Windows.Forms.Label lblRole;
        private BrewHaven.WinForms.Controls.InputPanel pnlRole;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboRole;
        private System.Windows.Forms.FlowLayoutPanel flowBranch;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.FlowLayoutPanel flowPassword;
        private System.Windows.Forms.Label lblPassword;
        private BrewHaven.WinForms.Controls.InputPanel pnlPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.FlowLayoutPanel flowStatus;
        private System.Windows.Forms.Label lblStatus;
        private BrewHaven.WinForms.Controls.InputPanel pnlStatus;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboStatus;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
