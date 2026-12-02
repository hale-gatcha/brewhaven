#nullable disable
namespace BrewHaven.WinForms.Forms.Archive
{
    partial class ArchiveReasonDialog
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
            this.tlpFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblRecord = new System.Windows.Forms.Label();
            this.lblReason = new System.Windows.Forms.Label();
            this.pnlReason = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblCounter = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnArchive = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.tlpFields.SuspendLayout();
            this.pnlReason.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTitle.Size = new System.Drawing.Size(464, 36);
            this.lblTitle.Text = "Archive record";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            //
            // tlpFields
            //
            this.tlpFields.ColumnCount = 1;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.Controls.Add(this.lblRecord, 0, 0);
            this.tlpFields.Controls.Add(this.lblReason, 0, 1);
            this.tlpFields.Controls.Add(this.pnlReason, 0, 2);
            this.tlpFields.Controls.Add(this.lblCounter, 0, 3);
            this.tlpFields.RowCount = 4;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
            //
            // lblRecord
            //
            this.lblRecord.AutoSize = true;
            this.lblRecord.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblRecord.MaximumSize = new System.Drawing.Size(460, 0);
            this.lblRecord.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblRecord.Text = "";
            this.lblRecord.UseMnemonic = false;
            this.lblRecord.Name = "lblRecord";
            //
            // lblReason
            //
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblReason.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblReason.Text = "REASON (OPTIONAL)";
            this.lblReason.UseMnemonic = false;
            this.lblReason.Name = "lblReason";
            //
            // pnlReason
            //
            this.pnlReason.Controls.Add(this.txtReason);
            this.pnlReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReason.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReason.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
            this.pnlReason.Name = "pnlReason";
            //
            // txtReason
            //
            this.txtReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtReason.MaxLength = 250;
            this.txtReason.Multiline = true;
            this.txtReason.PlaceholderText = "e.g. Duplicate record, moved away, no longer used...";
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.Name = "txtReason";
            this.txtReason.TextChanged += new System.EventHandler(this.TxtReason_TextChanged);
            //
            // lblCounter
            //
            this.lblCounter.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblCounter.AutoSize = true;
            this.lblCounter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCounter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCounter.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblCounter.Text = "0 / 250";
            this.lblCounter.UseMnemonic = false;
            this.lblCounter.Name = "lblCounter";
            //
            // flowButtons
            //
            this.flowButtons.Controls.Add(this.btnArchive);
            this.flowButtons.Controls.Add(this.btnCancel);
            this.flowButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowButtons.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flowButtons.Size = new System.Drawing.Size(464, 50);
            this.flowButtons.Name = "flowButtons";
            //
            // btnArchive
            //
            this.btnArchive.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnArchive.Size = new System.Drawing.Size(110, 38);
            this.btnArchive.Text = "Archive";
            this.btnArchive.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Danger;
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Click += new System.EventHandler(this.BtnArchive_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancel.Size = new System.Drawing.Size(100, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Ghost;
            this.btnCancel.Name = "btnCancel";
            //
            // ArchiveReasonDialog
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(520, 330);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 18, 28, 20);
            this.Text = "Archive";
            this.CancelButton = this.btnCancel;
            this.Name = "ArchiveReasonDialog";
            this.Load += new System.EventHandler(this.ArchiveReasonDialog_Load);
            this.pnlReason.ResumeLayout(false);
            this.pnlReason.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.Label lblReason;
        private BrewHaven.WinForms.Controls.InputPanel pnlReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label lblCounter;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnArchive;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
    }
}
