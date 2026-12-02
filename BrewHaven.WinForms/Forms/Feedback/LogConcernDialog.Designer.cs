#nullable disable
namespace BrewHaven.WinForms.Forms.Feedback
{
    partial class LogConcernDialog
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
            this.flowCustomer = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlCustomer = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboCustomer = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowBranch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtBranch = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.flowGuestName = new System.Windows.Forms.FlowLayoutPanel();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.pnlGuestName = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.flowGuestContact = new System.Windows.Forms.FlowLayoutPanel();
            this.lblGuestContact = new System.Windows.Forms.Label();
            this.pnlGuestContact = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtGuestContact = new System.Windows.Forms.TextBox();
            this.flowType = new System.Windows.Forms.FlowLayoutPanel();
            this.lblType = new System.Windows.Forms.Label();
            this.pnlType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowCategory = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategory = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboCategory = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowSubject = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSubject = new System.Windows.Forms.Label();
            this.pnlSubject = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.flowRating = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRating = new System.Windows.Forms.Label();
            this.pnlRating = new BrewHaven.WinForms.Controls.InputPanel();
            this.numRating = new System.Windows.Forms.NumericUpDown();
            this.flowMessage = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMessage = new System.Windows.Forms.Label();
            this.pnlMessage = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowCustomer.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.flowBranch.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.flowGuestName.SuspendLayout();
            this.pnlGuestName.SuspendLayout();
            this.flowGuestContact.SuspendLayout();
            this.pnlGuestContact.SuspendLayout();
            this.flowType.SuspendLayout();
            this.pnlType.SuspendLayout();
            this.flowCategory.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.flowSubject.SuspendLayout();
            this.pnlSubject.SuspendLayout();
            this.flowRating.SuspendLayout();
            this.pnlRating.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRating)).BeginInit();
            this.flowMessage.SuspendLayout();
            this.pnlMessage.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.flowCustomer, 0, 0);
            this.tlpFields.Controls.Add(this.flowBranch, 1, 0);
            this.tlpFields.Controls.Add(this.flowGuestName, 0, 1);
            this.tlpFields.Controls.Add(this.flowGuestContact, 1, 1);
            this.tlpFields.Controls.Add(this.flowType, 0, 2);
            this.tlpFields.Controls.Add(this.flowCategory, 1, 2);
            this.tlpFields.Controls.Add(this.flowSubject, 0, 3);
            this.tlpFields.Controls.Add(this.flowRating, 1, 3);
            this.tlpFields.Controls.Add(this.flowMessage, 0, 4);
            this.tlpFields.Controls.Add(this.lblNote, 0, 5);
            this.tlpFields.RowCount = 6;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.flowMessage, 2);
            this.tlpFields.SetColumnSpan(this.lblNote, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Name = "tlpFields";
            // 
            // flowCustomer
            // 
            this.flowCustomer.Controls.Add(this.lblCustomer);
            this.flowCustomer.Controls.Add(this.pnlCustomer);
            this.flowCustomer.AutoSize = true;
            this.flowCustomer.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowCustomer.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCustomer.WrapContents = false;
            this.flowCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowCustomer.Name = "flowCustomer";
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCustomer.Text = "CUSTOMER";
            this.lblCustomer.UseMnemonic = false;
            this.lblCustomer.Name = "lblCustomer";
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.Controls.Add(this.cboCustomer);
            this.pnlCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCustomer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCustomer.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlCustomer.Size = new System.Drawing.Size(310, 38);
            this.pnlCustomer.Name = "pnlCustomer";
            // 
            // cboCustomer
            // 
            this.cboCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCustomer.ItemHeight = 24;
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.CboCustomer_SelectedIndexChanged);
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
            this.pnlBranch.Controls.Add(this.txtBranch);
            this.pnlBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlBranch.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBranch.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlBranch.Size = new System.Drawing.Size(310, 36);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // txtBranch
            // 
            this.txtBranch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtBranch.TabStop = false;
            this.txtBranch.WordWrap = true;
            this.txtBranch.Name = "txtBranch";
            // 
            // flowGuestName
            // 
            this.flowGuestName.Controls.Add(this.lblGuestName);
            this.flowGuestName.Controls.Add(this.pnlGuestName);
            this.flowGuestName.AutoSize = true;
            this.flowGuestName.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowGuestName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowGuestName.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowGuestName.WrapContents = false;
            this.flowGuestName.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowGuestName.Name = "flowGuestName";
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblGuestName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblGuestName.Text = "WALK-IN GUEST NAME";
            this.lblGuestName.UseMnemonic = false;
            this.lblGuestName.Name = "lblGuestName";
            // 
            // pnlGuestName
            // 
            this.pnlGuestName.Controls.Add(this.txtGuestName);
            this.pnlGuestName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGuestName.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGuestName.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlGuestName.Size = new System.Drawing.Size(310, 36);
            this.pnlGuestName.Name = "pnlGuestName";
            // 
            // txtGuestName
            // 
            this.txtGuestName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGuestName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGuestName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtGuestName.MaxLength = 100;
            this.txtGuestName.PlaceholderText = "Optional";
            this.txtGuestName.Name = "txtGuestName";
            // 
            // flowGuestContact
            // 
            this.flowGuestContact.Controls.Add(this.lblGuestContact);
            this.flowGuestContact.Controls.Add(this.pnlGuestContact);
            this.flowGuestContact.AutoSize = true;
            this.flowGuestContact.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowGuestContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowGuestContact.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowGuestContact.WrapContents = false;
            this.flowGuestContact.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowGuestContact.Name = "flowGuestContact";
            // 
            // lblGuestContact
            // 
            this.lblGuestContact.AutoSize = true;
            this.lblGuestContact.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblGuestContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblGuestContact.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblGuestContact.Text = "WALK-IN GUEST CONTACT";
            this.lblGuestContact.UseMnemonic = false;
            this.lblGuestContact.Name = "lblGuestContact";
            // 
            // pnlGuestContact
            // 
            this.pnlGuestContact.Controls.Add(this.txtGuestContact);
            this.pnlGuestContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlGuestContact.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGuestContact.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlGuestContact.Size = new System.Drawing.Size(310, 36);
            this.pnlGuestContact.Name = "pnlGuestContact";
            // 
            // txtGuestContact
            // 
            this.txtGuestContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGuestContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGuestContact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtGuestContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtGuestContact.MaxLength = 11;
            this.txtGuestContact.PlaceholderText = "Optional, e.g. 09171234567";
            this.txtGuestContact.Name = "txtGuestContact";
            this.txtGuestContact.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DigitsOnly_KeyPress);
            // 
            // flowType
            // 
            this.flowType.Controls.Add(this.lblType);
            this.flowType.Controls.Add(this.pnlType);
            this.flowType.AutoSize = true;
            this.flowType.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowType.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowType.WrapContents = false;
            this.flowType.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowType.Name = "flowType";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblType.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblType.Text = "TYPE *";
            this.lblType.UseMnemonic = false;
            this.lblType.Name = "lblType";
            // 
            // pnlType
            // 
            this.pnlType.Controls.Add(this.cboType);
            this.pnlType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlType.Margin = new System.Windows.Forms.Padding(0);
            this.pnlType.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlType.Size = new System.Drawing.Size(310, 38);
            this.pnlType.Name = "pnlType";
            // 
            // cboType
            // 
            this.cboType.Items.AddRange(new object[] { "Feedback", "Inquiry", "Complaint" });
            this.cboType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboType.ItemHeight = 24;
            this.cboType.Name = "cboType";
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.CboType_SelectedIndexChanged);
            // 
            // flowCategory
            // 
            this.flowCategory.Controls.Add(this.lblCategory);
            this.flowCategory.Controls.Add(this.pnlCategory);
            this.flowCategory.AutoSize = true;
            this.flowCategory.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowCategory.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCategory.WrapContents = false;
            this.flowCategory.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowCategory.Name = "flowCategory";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblCategory.Text = "CATEGORY *";
            this.lblCategory.UseMnemonic = false;
            this.lblCategory.Name = "lblCategory";
            // 
            // pnlCategory
            // 
            this.pnlCategory.Controls.Add(this.cboCategory);
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCategory.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCategory.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlCategory.Size = new System.Drawing.Size(310, 38);
            this.pnlCategory.Name = "pnlCategory";
            // 
            // cboCategory
            // 
            this.cboCategory.Items.AddRange(new object[] { "Service", "Product Quality", "Cleanliness", "Price", "Wait Time", "Ambiance", "Staff Behavior", "Other" });
            this.cboCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCategory.ItemHeight = 24;
            this.cboCategory.Name = "cboCategory";
            // 
            // flowSubject
            // 
            this.flowSubject.Controls.Add(this.lblSubject);
            this.flowSubject.Controls.Add(this.pnlSubject);
            this.flowSubject.AutoSize = true;
            this.flowSubject.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowSubject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowSubject.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowSubject.WrapContents = false;
            this.flowSubject.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowSubject.Name = "flowSubject";
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblSubject.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblSubject.Text = "SUBJECT *";
            this.lblSubject.UseMnemonic = false;
            this.lblSubject.Name = "lblSubject";
            // 
            // pnlSubject
            // 
            this.pnlSubject.Controls.Add(this.txtSubject);
            this.pnlSubject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlSubject.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSubject.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlSubject.Size = new System.Drawing.Size(310, 36);
            this.pnlSubject.Name = "pnlSubject";
            // 
            // txtSubject
            // 
            this.txtSubject.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSubject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSubject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtSubject.MaxLength = 150;
            this.txtSubject.Name = "txtSubject";
            // 
            // flowRating
            // 
            this.flowRating.Controls.Add(this.lblRating);
            this.flowRating.Controls.Add(this.pnlRating);
            this.flowRating.AutoSize = true;
            this.flowRating.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowRating.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowRating.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRating.WrapContents = false;
            this.flowRating.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowRating.Name = "flowRating";
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRating.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRating.Text = "RATING (1-5) *";
            this.lblRating.UseMnemonic = false;
            this.lblRating.Name = "lblRating";
            // 
            // pnlRating
            // 
            this.pnlRating.Controls.Add(this.numRating);
            this.pnlRating.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRating.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRating.Padding = new System.Windows.Forms.Padding(10, 8, 4, 4);
            this.pnlRating.Size = new System.Drawing.Size(310, 36);
            this.pnlRating.Name = "pnlRating";
            // 
            // numRating
            // 
            this.numRating.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numRating.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numRating.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.numRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.numRating.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numRating.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numRating.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.numRating.Name = "numRating";
            // 
            // flowMessage
            // 
            this.flowMessage.Controls.Add(this.lblMessage);
            this.flowMessage.Controls.Add(this.pnlMessage);
            this.flowMessage.AutoSize = true;
            this.flowMessage.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowMessage.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMessage.WrapContents = false;
            this.flowMessage.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowMessage.Name = "flowMessage";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblMessage.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblMessage.Text = "MESSAGE *";
            this.lblMessage.UseMnemonic = false;
            this.lblMessage.Name = "lblMessage";
            // 
            // pnlMessage
            // 
            this.pnlMessage.Controls.Add(this.txtMessage);
            this.pnlMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlMessage.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMessage.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlMessage.Size = new System.Drawing.Size(638, 120);
            this.pnlMessage.Name = "pnlMessage";
            // 
            // txtMessage
            // 
            this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtMessage.Multiline = true;
            this.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMessage.AcceptsReturn = true;
            this.txtMessage.MaxLength = 4000;
            this.txtMessage.Name = "txtMessage";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblNote.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblNote.Text = "Message needs at least 10 characters. Rating is required only for Feedback. Status is set to Open; an Admin will follow it up.";
            this.lblNote.UseMnemonic = false;
            this.lblNote.Name = "lblNote";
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
            this.lblTitle.Text = "Log a customer concern";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // LogConcernDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(716, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Log Customer Concern";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "LogConcernDialog";
            this.Load += new System.EventHandler(this.LogConcernDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlMessage.ResumeLayout(false);
            this.pnlMessage.PerformLayout();
            this.flowMessage.ResumeLayout(false);
            this.flowMessage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRating)).EndInit();
            this.pnlRating.ResumeLayout(false);
            this.pnlRating.PerformLayout();
            this.flowRating.ResumeLayout(false);
            this.flowRating.PerformLayout();
            this.pnlSubject.ResumeLayout(false);
            this.pnlSubject.PerformLayout();
            this.flowSubject.ResumeLayout(false);
            this.flowSubject.PerformLayout();
            this.pnlCategory.ResumeLayout(false);
            this.pnlCategory.PerformLayout();
            this.flowCategory.ResumeLayout(false);
            this.flowCategory.PerformLayout();
            this.pnlType.ResumeLayout(false);
            this.pnlType.PerformLayout();
            this.flowType.ResumeLayout(false);
            this.flowType.PerformLayout();
            this.pnlGuestContact.ResumeLayout(false);
            this.pnlGuestContact.PerformLayout();
            this.flowGuestContact.ResumeLayout(false);
            this.flowGuestContact.PerformLayout();
            this.pnlGuestName.ResumeLayout(false);
            this.pnlGuestName.PerformLayout();
            this.flowGuestName.ResumeLayout(false);
            this.flowGuestName.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowBranch.ResumeLayout(false);
            this.flowBranch.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.flowCustomer.ResumeLayout(false);
            this.flowCustomer.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.FlowLayoutPanel flowCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private BrewHaven.WinForms.Controls.InputPanel pnlCustomer;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboCustomer;
        private System.Windows.Forms.FlowLayoutPanel flowBranch;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtBranch;
        private System.Windows.Forms.FlowLayoutPanel flowGuestName;
        private System.Windows.Forms.Label lblGuestName;
        private BrewHaven.WinForms.Controls.InputPanel pnlGuestName;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.FlowLayoutPanel flowGuestContact;
        private System.Windows.Forms.Label lblGuestContact;
        private BrewHaven.WinForms.Controls.InputPanel pnlGuestContact;
        private System.Windows.Forms.TextBox txtGuestContact;
        private System.Windows.Forms.FlowLayoutPanel flowType;
        private System.Windows.Forms.Label lblType;
        private BrewHaven.WinForms.Controls.InputPanel pnlType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboType;
        private System.Windows.Forms.FlowLayoutPanel flowCategory;
        private System.Windows.Forms.Label lblCategory;
        private BrewHaven.WinForms.Controls.InputPanel pnlCategory;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboCategory;
        private System.Windows.Forms.FlowLayoutPanel flowSubject;
        private System.Windows.Forms.Label lblSubject;
        private BrewHaven.WinForms.Controls.InputPanel pnlSubject;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.FlowLayoutPanel flowRating;
        private System.Windows.Forms.Label lblRating;
        private BrewHaven.WinForms.Controls.InputPanel pnlRating;
        private System.Windows.Forms.NumericUpDown numRating;
        private System.Windows.Forms.FlowLayoutPanel flowMessage;
        private System.Windows.Forms.Label lblMessage;
        private BrewHaven.WinForms.Controls.InputPanel pnlMessage;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
