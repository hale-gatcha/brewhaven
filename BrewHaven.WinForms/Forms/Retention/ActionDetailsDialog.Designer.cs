#nullable disable
namespace BrewHaven.WinForms.Forms.Retention
{
    partial class ActionDetailsDialog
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
            this.lblOutcome = new BrewHaven.WinForms.Controls.PillLabel();
            this.pnlHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReturned = new System.Windows.Forms.Label();
            this.pnlCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.tlpFields = new BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel();
            this.lblReason = new System.Windows.Forms.Label();
            this.pnlReason = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtReason = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnClose = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.tlpFields.SuspendLayout();
            this.pnlReason.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTitle.Size = new System.Drawing.Size(560, 40);
            this.lblTitle.Text = "Retention action";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // lblOutcome
            // 
            this.lblOutcome.Dock = System.Windows.Forms.DockStyle.None;
            this.lblOutcome.Location = new System.Drawing.Point(0, 0);
            this.lblOutcome.Text = "";
            this.lblOutcome.Name = "lblOutcome";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblOutcome);
            this.pnlHeader.Controls.Add(this.lblReturned);
            this.pnlHeader.AutoSize = true;
            this.pnlHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblReturned
            // 
            this.lblReturned.AutoSize = true;
            this.lblReturned.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturned.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReturned.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblReturned.Text = "";
            this.lblReturned.UseMnemonic = false;
            this.lblReturned.Name = "lblReturned";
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
            this.tlpFields.Controls.Add(this.lblReason, 0, 0);
            this.tlpFields.Controls.Add(this.pnlReason, 1, 0);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.RowCount = 1;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.Name = "tlpFields";
            // 
            // lblReason
            // 
            this.lblReason.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReason.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.lblReason.Text = "REASON";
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
            this.pnlReason.Size = new System.Drawing.Size(380, 130);
            this.pnlReason.Name = "pnlReason";
            // 
            // txtReason
            // 
            this.txtReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtReason.Multiline = true;
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.TabStop = false;
            this.txtReason.Name = "txtReason";
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnClose);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.pnlButtons.Size = new System.Drawing.Size(560, 54);
            this.pnlButtons.Name = "pnlButtons";
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.Size = new System.Drawing.Size(110, 40);
            this.btnClose.Text = "Close";
            this.btnClose.Name = "btnClose";
            // 
            // ActionDetailsDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(640, 660);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Padding = new System.Windows.Forms.Padding(24, 14, 24, 20);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Action Details";
            this.Load += new System.EventHandler(this.ActionDetailsDialog_Load);
            this.Name = "ActionDetailsDialog";
            this.pnlButtons.ResumeLayout(false);
            this.pnlButtons.PerformLayout();
            this.pnlReason.ResumeLayout(false);
            this.pnlReason.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private BrewHaven.WinForms.Controls.PillLabel lblOutcome;
        private System.Windows.Forms.FlowLayoutPanel pnlHeader;
        private System.Windows.Forms.Label lblReturned;
        private BrewHaven.WinForms.Controls.CardPanel pnlCard;
        private BrewHaven.WinForms.Controls.Dashboard.BufferedTableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblReason;
        private BrewHaven.WinForms.Controls.InputPanel pnlReason;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtReason;
        private System.Windows.Forms.Panel pnlButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnClose;
    }
}
