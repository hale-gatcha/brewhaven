#nullable disable
namespace BrewHaven.WinForms.Forms.Customers
{
    partial class QuickCustomerForm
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
            this.pnlRecentCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.colEdit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colArchive = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.pnlEntryCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowEntry = new System.Windows.Forms.FlowLayoutPanel();
            this.flowName = new System.Windows.Forms.FlowLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlName = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.flowContact = new System.Windows.Forms.FlowLayoutPanel();
            this.lblContact = new System.Windows.Forms.Label();
            this.pnlContact = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.flowEmail = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmail = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.flowEntryButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnClear = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblEntryTitle = new System.Windows.Forms.Label();
            this.pnlRecentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.pnlSpacer.SuspendLayout();
            this.pnlEntryCard.SuspendLayout();
            this.flowEntry.SuspendLayout();
            this.flowName.SuspendLayout();
            this.pnlName.SuspendLayout();
            this.flowContact.SuspendLayout();
            this.pnlContact.SuspendLayout();
            this.flowEmail.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            this.flowEntryButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRecentCard
            // 
            this.pnlRecentCard.Controls.Add(this.dgvRecent);
            this.pnlRecentCard.Controls.Add(this.lblRecentTitle);
            this.pnlRecentCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRecentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecentCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRecentCard.Name = "pnlRecentCard";
            // 
            // dgvRecent
            // 
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colEdit, this.colArchive });
            this.dgvRecent.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvRecent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.AllowUserToAddRows = false;
            this.dgvRecent.AllowUserToDeleteRows = false;
            this.dgvRecent.ReadOnly = true;
            this.dgvRecent.RowHeadersVisible = false;
            this.dgvRecent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecent.MultiSelect = false;
            this.dgvRecent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvRecent_CellClick);
            this.dgvRecent.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvRecent_DataBindingComplete);
            // 
            // colEdit
            // 
            this.colEdit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colEdit.HeaderText = "";
            this.colEdit.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colEdit.Tag = "Primary";
            this.colEdit.Text = "Edit";
            this.colEdit.UseColumnTextForButtonValue = true;
            this.colEdit.Width = 80;
            this.colEdit.Name = "colEdit";
            // 
            // colArchive
            // 
            this.colArchive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colArchive.HeaderText = "";
            this.colArchive.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colArchive.Tag = "Danger";
            this.colArchive.Text = "Archive";
            this.colArchive.UseColumnTextForButtonValue = true;
            this.colArchive.Width = 96;
            this.colArchive.Name = "colArchive";
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblRecentTitle.Size = new System.Drawing.Size(300, 30);
            this.lblRecentTitle.Text = "Recently recorded customers";
            this.lblRecentTitle.UseMnemonic = false;
            this.lblRecentTitle.Name = "lblRecentTitle";
            // 
            // pnlSpacer
            // 
            this.pnlSpacer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpacer.Size = new System.Drawing.Size(16, 16);
            this.pnlSpacer.Name = "pnlSpacer";
            // 
            // pnlEntryCard
            // 
            this.pnlEntryCard.Controls.Add(this.flowEntry);
            this.pnlEntryCard.Controls.Add(this.lblEntryTitle);
            this.pnlEntryCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlEntryCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntryCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlEntryCard.Size = new System.Drawing.Size(1100, 130);
            this.pnlEntryCard.Name = "pnlEntryCard";
            // 
            // flowEntry
            // 
            this.flowEntry.Controls.Add(this.flowName);
            this.flowEntry.Controls.Add(this.flowContact);
            this.flowEntry.Controls.Add(this.flowEmail);
            this.flowEntry.Controls.Add(this.flowEntryButtons);
            this.flowEntry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowEntry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowEntry.Name = "flowEntry";
            // 
            // flowName
            // 
            this.flowName.Controls.Add(this.lblName);
            this.flowName.Controls.Add(this.pnlName);
            this.flowName.AutoSize = true;
            this.flowName.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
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
            this.lblName.Text = "NAME *";
            this.lblName.UseMnemonic = false;
            this.lblName.Name = "lblName";
            // 
            // pnlName
            // 
            this.pnlName.Controls.Add(this.txtName);
            this.pnlName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlName.Margin = new System.Windows.Forms.Padding(0);
            this.pnlName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlName.Size = new System.Drawing.Size(240, 36);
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
            this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Entry_KeyDown);
            // 
            // flowContact
            // 
            this.flowContact.Controls.Add(this.lblContact);
            this.flowContact.Controls.Add(this.pnlContact);
            this.flowContact.AutoSize = true;
            this.flowContact.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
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
            this.pnlContact.Size = new System.Drawing.Size(170, 36);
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
            this.txtContact.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Entry_KeyDown);
            // 
            // flowEmail
            // 
            this.flowEmail.Controls.Add(this.lblEmail);
            this.flowEmail.Controls.Add(this.pnlEmail);
            this.flowEmail.AutoSize = true;
            this.flowEmail.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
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
            this.pnlEmail.Size = new System.Drawing.Size(240, 36);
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
            this.txtEmail.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Entry_KeyDown);
            // 
            // flowEntryButtons
            // 
            this.flowEntryButtons.Controls.Add(this.btnSave);
            this.flowEntryButtons.Controls.Add(this.btnClear);
            this.flowEntryButtons.AutoSize = true;
            this.flowEntryButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowEntryButtons.Margin = new System.Windows.Forms.Padding(0, 22, 0, 0);
            this.flowEntryButtons.Name = "flowEntryButtons";
            // 
            // btnSave
            // 
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSave.Size = new System.Drawing.Size(100, 38);
            this.btnSave.Text = "Save";
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnClear.Size = new System.Drawing.Size(100, 38);
            this.btnClear.Text = "Clear";
            this.btnClear.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Ghost;
            this.btnClear.Name = "btnClear";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // lblEntryTitle
            // 
            this.lblEntryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEntryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblEntryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblEntryTitle.Size = new System.Drawing.Size(300, 30);
            this.lblEntryTitle.Text = "Record customer information";
            this.lblEntryTitle.UseMnemonic = false;
            this.lblEntryTitle.Name = "lblEntryTitle";
            // 
            // QuickCustomerForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlRecentCard);
            this.Controls.Add(this.pnlSpacer);
            this.Controls.Add(this.pnlEntryCard);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Record Customer Information";
            this.Name = "QuickCustomerForm";
            this.Load += new System.EventHandler(this.QuickCustomerForm_Load);
            this.flowEntryButtons.ResumeLayout(false);
            this.flowEntryButtons.PerformLayout();
            this.pnlEmail.ResumeLayout(false);
            this.pnlEmail.PerformLayout();
            this.flowEmail.ResumeLayout(false);
            this.flowEmail.PerformLayout();
            this.pnlContact.ResumeLayout(false);
            this.pnlContact.PerformLayout();
            this.flowContact.ResumeLayout(false);
            this.flowContact.PerformLayout();
            this.pnlName.ResumeLayout(false);
            this.pnlName.PerformLayout();
            this.flowName.ResumeLayout(false);
            this.flowName.PerformLayout();
            this.flowEntry.ResumeLayout(false);
            this.flowEntry.PerformLayout();
            this.pnlEntryCard.ResumeLayout(false);
            this.pnlEntryCard.PerformLayout();
            this.pnlSpacer.ResumeLayout(false);
            this.pnlSpacer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.pnlRecentCard.ResumeLayout(false);
            this.pnlRecentCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BrewHaven.WinForms.Controls.CardPanel pnlRecentCard;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.DataGridViewButtonColumn colEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colArchive;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.Panel pnlSpacer;
        private BrewHaven.WinForms.Controls.CardPanel pnlEntryCard;
        private System.Windows.Forms.FlowLayoutPanel flowEntry;
        private System.Windows.Forms.FlowLayoutPanel flowName;
        private System.Windows.Forms.Label lblName;
        private BrewHaven.WinForms.Controls.InputPanel pnlName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.FlowLayoutPanel flowContact;
        private System.Windows.Forms.Label lblContact;
        private BrewHaven.WinForms.Controls.InputPanel pnlContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.FlowLayoutPanel flowEmail;
        private System.Windows.Forms.Label lblEmail;
        private BrewHaven.WinForms.Controls.InputPanel pnlEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.FlowLayoutPanel flowEntryButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnClear;
        private System.Windows.Forms.Label lblEntryTitle;
    }
}
