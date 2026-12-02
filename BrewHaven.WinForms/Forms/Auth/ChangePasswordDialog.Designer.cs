#nullable disable
namespace BrewHaven.WinForms.Forms.Auth
{
    partial class ChangePasswordDialog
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
            this.pnlCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.pnlCurrent = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCurrent = new System.Windows.Forms.TextBox();
            this.lblNew = new System.Windows.Forms.Label();
            this.pnlNew = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtNew = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.pnlConfirm = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlCard.SuspendLayout();
            this.pnlCurrent.SuspendLayout();
            this.pnlNew.SuspendLayout();
            this.pnlConfirm.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Size = new System.Drawing.Size(412, 36);
            this.lblTitle.Text = "Change your password";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            //
            // pnlCard
            //
            this.pnlCard.Controls.Add(this.lblCurrent);
            this.pnlCard.Controls.Add(this.pnlCurrent);
            this.pnlCard.Controls.Add(this.lblNew);
            this.pnlCard.Controls.Add(this.pnlNew);
            this.pnlCard.Controls.Add(this.lblConfirm);
            this.pnlCard.Controls.Add(this.pnlConfirm);
            this.pnlCard.Controls.Add(this.lblHint);
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCard.Location = new System.Drawing.Point(24, 64);
            this.pnlCard.Size = new System.Drawing.Size(412, 268);
            this.pnlCard.Name = "pnlCard";
            //
            // lblCurrent
            //
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCurrent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCurrent.Location = new System.Drawing.Point(20, 16);
            this.lblCurrent.Text = "CURRENT PASSWORD *";
            this.lblCurrent.UseMnemonic = false;
            this.lblCurrent.Name = "lblCurrent";
            //
            // pnlCurrent
            //
            this.pnlCurrent.Controls.Add(this.txtCurrent);
            this.pnlCurrent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCurrent.Location = new System.Drawing.Point(20, 38);
            this.pnlCurrent.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlCurrent.Size = new System.Drawing.Size(372, 36);
            this.pnlCurrent.Name = "pnlCurrent";
            //
            // txtCurrent
            //
            this.txtCurrent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCurrent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCurrent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCurrent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCurrent.MaxLength = 128;
            this.txtCurrent.UseSystemPasswordChar = true;
            this.txtCurrent.TabIndex = 0;
            this.txtCurrent.Name = "txtCurrent";
            //
            // lblNew
            //
            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblNew.Location = new System.Drawing.Point(20, 86);
            this.lblNew.Text = "NEW PASSWORD *";
            this.lblNew.UseMnemonic = false;
            this.lblNew.Name = "lblNew";
            //
            // pnlNew
            //
            this.pnlNew.Controls.Add(this.txtNew);
            this.pnlNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlNew.Location = new System.Drawing.Point(20, 108);
            this.pnlNew.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlNew.Size = new System.Drawing.Size(372, 36);
            this.pnlNew.Name = "pnlNew";
            //
            // txtNew
            //
            this.txtNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtNew.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtNew.MaxLength = 128;
            this.txtNew.UseSystemPasswordChar = true;
            this.txtNew.TabIndex = 1;
            this.txtNew.Name = "txtNew";
            //
            // lblConfirm
            //
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblConfirm.Location = new System.Drawing.Point(20, 156);
            this.lblConfirm.Text = "CONFIRM NEW PASSWORD *";
            this.lblConfirm.UseMnemonic = false;
            this.lblConfirm.Name = "lblConfirm";
            //
            // pnlConfirm
            //
            this.pnlConfirm.Controls.Add(this.txtConfirm);
            this.pnlConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlConfirm.Location = new System.Drawing.Point(20, 178);
            this.pnlConfirm.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlConfirm.Size = new System.Drawing.Size(372, 36);
            this.pnlConfirm.Name = "pnlConfirm";
            //
            // txtConfirm
            //
            this.txtConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtConfirm.MaxLength = 128;
            this.txtConfirm.UseSystemPasswordChar = true;
            this.txtConfirm.TabIndex = 2;
            this.txtConfirm.Name = "txtConfirm";
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblHint.Location = new System.Drawing.Point(20, 228);
            this.lblHint.Text = "";
            this.lblHint.UseMnemonic = false;
            this.lblHint.Name = "lblHint";
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(316, 350);
            this.btnSave.Size = new System.Drawing.Size(120, 38);
            this.btnSave.Text = "Save";
            this.btnSave.TabIndex = 3;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(196, 350);
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Name = "btnCancel";
            //
            // ChangePasswordDialog
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(460, 410);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Change Password";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "ChangePasswordDialog";
            this.Load += new System.EventHandler(this.ChangePasswordDialog_Load);
            this.pnlConfirm.ResumeLayout(false);
            this.pnlConfirm.PerformLayout();
            this.pnlNew.ResumeLayout(false);
            this.pnlNew.PerformLayout();
            this.pnlCurrent.ResumeLayout(false);
            this.pnlCurrent.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlCard;
        private System.Windows.Forms.Label lblCurrent;
        private BrewHaven.WinForms.Controls.InputPanel pnlCurrent;
        private System.Windows.Forms.TextBox txtCurrent;
        private System.Windows.Forms.Label lblNew;
        private BrewHaven.WinForms.Controls.InputPanel pnlNew;
        private System.Windows.Forms.TextBox txtNew;
        private System.Windows.Forms.Label lblConfirm;
        private BrewHaven.WinForms.Controls.InputPanel pnlConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblHint;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
    }
}
