#nullable disable
namespace BrewHaven.WinForms.Forms.Auth
{
    partial class LoginForm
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
            this.tlpStack = new System.Windows.Forms.TableLayoutPanel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.flowUsername = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.pnlUsername = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.flowPassword = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlPassword = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnExit = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlBrand = new BrewHaven.WinForms.Controls.BrandPanel();
            this.pnlRight.SuspendLayout();
            this.tlpStack.SuspendLayout();
            this.flowUsername.SuspendLayout();
            this.pnlUsername.SuspendLayout();
            this.flowPassword.SuspendLayout();
            this.pnlPassword.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.tlpStack);
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Padding = new System.Windows.Forms.Padding(64, 0, 64, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Resize += new System.EventHandler(this.PnlRight_Resize);
            // 
            // tlpStack
            // 
            this.tlpStack.ColumnCount = 1;
            this.tlpStack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.tlpStack.Controls.Add(this.lblWelcome, 0, 0);
            this.tlpStack.Controls.Add(this.lblSubtitle, 0, 1);
            this.tlpStack.Controls.Add(this.flowUsername, 0, 2);
            this.tlpStack.Controls.Add(this.flowPassword, 0, 3);
            this.tlpStack.Controls.Add(this.btnLogin, 0, 4);
            this.tlpStack.Controls.Add(this.btnExit, 0, 5);
            this.tlpStack.RowCount = 6;
            this.tlpStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpStack.AutoSize = true;
            this.tlpStack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpStack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.tlpStack.Location = new System.Drawing.Point(64, 60);
            this.tlpStack.Name = "tlpStack";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblWelcome.Text = "Welcome back";
            this.lblWelcome.UseMnemonic = false;
            this.lblWelcome.Name = "lblWelcome";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 26);
            this.lblSubtitle.Text = "Log in to your Brew Haven account";
            this.lblSubtitle.UseMnemonic = false;
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // flowUsername
            // 
            this.flowUsername.Controls.Add(this.lblUsername);
            this.flowUsername.Controls.Add(this.pnlUsername);
            this.flowUsername.AutoSize = true;
            this.flowUsername.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowUsername.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowUsername.WrapContents = false;
            this.flowUsername.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.flowUsername.Name = "flowUsername";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblUsername.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblUsername.Text = "USERNAME";
            this.lblUsername.UseMnemonic = false;
            this.lblUsername.Name = "lblUsername";
            // 
            // pnlUsername
            // 
            this.pnlUsername.Controls.Add(this.txtUsername);
            this.pnlUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlUsername.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUsername.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlUsername.Size = new System.Drawing.Size(340, 36);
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
            // flowPassword
            // 
            this.flowPassword.Controls.Add(this.lblPassword);
            this.flowPassword.Controls.Add(this.pnlPassword);
            this.flowPassword.AutoSize = true;
            this.flowPassword.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowPassword.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPassword.WrapContents = false;
            this.flowPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.flowPassword.Name = "flowPassword";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPassword.Text = "PASSWORD";
            this.lblPassword.UseMnemonic = false;
            this.lblPassword.Name = "lblPassword";
            // 
            // pnlPassword
            // 
            this.pnlPassword.Controls.Add(this.txtPassword);
            this.pnlPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlPassword.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPassword.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlPassword.Size = new System.Drawing.Size(340, 36);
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
            // btnLogin
            // 
            this.btnLogin.Margin = new System.Windows.Forms.Padding(0, 10, 0, 8);
            this.btnLogin.Size = new System.Drawing.Size(340, 42);
            this.btnLogin.Text = "Log in";
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // btnExit
            // 
            this.btnExit.Margin = new System.Windows.Forms.Padding(0);
            this.btnExit.Size = new System.Drawing.Size(340, 38);
            this.btnExit.Text = "Exit";
            this.btnExit.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Ghost;
            this.btnExit.Name = "btnExit";
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // pnlBrand
            // 
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Size = new System.Drawing.Size(360, 520);
            this.pnlBrand.Name = "pnlBrand";
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBrand);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(860, 520);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Brew Haven - Log in";
            this.AcceptButton = this.btnLogin;
            this.Name = "LoginForm";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.Shown += new System.EventHandler(this.LoginForm_Shown);
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.flowPassword.ResumeLayout(false);
            this.flowPassword.PerformLayout();
            this.pnlUsername.ResumeLayout(false);
            this.pnlUsername.PerformLayout();
            this.flowUsername.ResumeLayout(false);
            this.flowUsername.PerformLayout();
            this.tlpStack.ResumeLayout(false);
            this.tlpStack.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.TableLayoutPanel tlpStack;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flowUsername;
        private System.Windows.Forms.Label lblUsername;
        private BrewHaven.WinForms.Controls.InputPanel pnlUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.FlowLayoutPanel flowPassword;
        private System.Windows.Forms.Label lblPassword;
        private BrewHaven.WinForms.Controls.InputPanel pnlPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private BrewHaven.WinForms.Controls.RoundedButton btnLogin;
        private BrewHaven.WinForms.Controls.RoundedButton btnExit;
        private BrewHaven.WinForms.Controls.BrandPanel pnlBrand;
    }
}
