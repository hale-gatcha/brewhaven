#nullable disable
namespace BrewHaven.WinForms.Forms.Feedback
{
    partial class ManageConcernDialog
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
            this.lblOriginal = new System.Windows.Forms.Label();
            this.flowTypeStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTypeStatus = new System.Windows.Forms.Label();
            this.flowBadges = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTypeBadge = new BrewHaven.WinForms.Controls.PillLabel();
            this.lblStatusBadge = new BrewHaven.WinForms.Controls.PillLabel();
            this.flowCategory = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategory = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCategory = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.flowCustomer = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlCustomer = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtCustomer = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.flowBranch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtBranch = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.flowSubject = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSubject = new System.Windows.Forms.Label();
            this.pnlSubject = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtSubject = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.flowRating = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRating = new System.Windows.Forms.Label();
            this.ratingStars = new BrewHaven.WinForms.Controls.StarRating();
            this.flowMessage = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMessage = new System.Windows.Forms.Label();
            this.pnlMessage = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtMessage = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.lblManagement = new System.Windows.Forms.Label();
            this.flowStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlStatus = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboStatus = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.flowResolution = new System.Windows.Forms.FlowLayoutPanel();
            this.lblResolution = new System.Windows.Forms.Label();
            this.pnlResolution = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtResolution = new System.Windows.Forms.TextBox();
            this.flowInternalNotes = new System.Windows.Forms.FlowLayoutPanel();
            this.lblInternalNotes = new System.Windows.Forms.Label();
            this.pnlInternalNotes = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtInternalNotes = new BrewHaven.WinForms.Controls.ReadOnlyTextBox();
            this.flowNewNote = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNewNote = new System.Windows.Forms.Label();
            this.pnlNewNote = new BrewHaven.WinForms.Controls.InputPanel();
            this.txtNewNote = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnCancel = new BrewHaven.WinForms.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpFields.SuspendLayout();
            this.flowTypeStatus.SuspendLayout();
            this.flowBadges.SuspendLayout();
            this.flowCategory.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.flowCustomer.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.flowBranch.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.flowSubject.SuspendLayout();
            this.pnlSubject.SuspendLayout();
            this.flowRating.SuspendLayout();
            this.flowMessage.SuspendLayout();
            this.pnlMessage.SuspendLayout();
            this.flowStatus.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.flowResolution.SuspendLayout();
            this.pnlResolution.SuspendLayout();
            this.flowInternalNotes.SuspendLayout();
            this.pnlInternalNotes.SuspendLayout();
            this.flowNewNote.SuspendLayout();
            this.pnlNewNote.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 328F));
            this.tlpFields.Controls.Add(this.lblOriginal, 0, 0);
            this.tlpFields.Controls.Add(this.flowTypeStatus, 0, 1);
            this.tlpFields.Controls.Add(this.flowCategory, 1, 1);
            this.tlpFields.Controls.Add(this.flowCustomer, 0, 2);
            this.tlpFields.Controls.Add(this.flowBranch, 1, 2);
            this.tlpFields.Controls.Add(this.flowSubject, 0, 3);
            this.tlpFields.Controls.Add(this.flowRating, 1, 3);
            this.tlpFields.Controls.Add(this.flowMessage, 0, 4);
            this.tlpFields.Controls.Add(this.lblManagement, 0, 5);
            this.tlpFields.Controls.Add(this.flowStatus, 0, 6);
            this.tlpFields.Controls.Add(this.flowResolution, 0, 7);
            this.tlpFields.Controls.Add(this.flowInternalNotes, 0, 8);
            this.tlpFields.Controls.Add(this.flowNewNote, 0, 9);
            this.tlpFields.Controls.Add(this.lblNote, 0, 10);
            this.tlpFields.RowCount = 11;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.SetColumnSpan(this.lblOriginal, 2);
            this.tlpFields.SetColumnSpan(this.flowMessage, 2);
            this.tlpFields.SetColumnSpan(this.lblManagement, 2);
            this.tlpFields.SetColumnSpan(this.flowResolution, 2);
            this.tlpFields.SetColumnSpan(this.flowInternalNotes, 2);
            this.tlpFields.SetColumnSpan(this.flowNewNote, 2);
            this.tlpFields.SetColumnSpan(this.lblNote, 2);
            this.tlpFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.AutoScroll = true;
            this.tlpFields.Name = "tlpFields";
            // 
            // lblOriginal
            // 
            this.lblOriginal.AutoSize = true;
            this.lblOriginal.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblOriginal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(125)))), ((int)(((byte)(90)))));
            this.lblOriginal.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.lblOriginal.Text = "ORIGINAL CONCERN (READ-ONLY)";
            this.lblOriginal.UseMnemonic = false;
            this.lblOriginal.Name = "lblOriginal";
            // 
            // flowTypeStatus
            // 
            this.flowTypeStatus.Controls.Add(this.lblTypeStatus);
            this.flowTypeStatus.Controls.Add(this.flowBadges);
            this.flowTypeStatus.AutoSize = true;
            this.flowTypeStatus.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowTypeStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowTypeStatus.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTypeStatus.WrapContents = false;
            this.flowTypeStatus.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowTypeStatus.Name = "flowTypeStatus";
            // 
            // lblTypeStatus
            // 
            this.lblTypeStatus.AutoSize = true;
            this.lblTypeStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTypeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTypeStatus.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTypeStatus.Text = "TYPE / CURRENT STATUS";
            this.lblTypeStatus.UseMnemonic = false;
            this.lblTypeStatus.Name = "lblTypeStatus";
            // 
            // flowBadges
            // 
            this.flowBadges.Controls.Add(this.lblTypeBadge);
            this.flowBadges.Controls.Add(this.lblStatusBadge);
            this.flowBadges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowBadges.Size = new System.Drawing.Size(310, 34);
            this.flowBadges.WrapContents = false;
            this.flowBadges.Margin = new System.Windows.Forms.Padding(0);
            this.flowBadges.Name = "flowBadges";
            // 
            // lblTypeBadge
            // 
            this.lblTypeBadge.Text = "TYPE";
            this.lblTypeBadge.Name = "lblTypeBadge";
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Text = "STATUS";
            this.lblStatusBadge.Name = "lblStatusBadge";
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
            this.lblCategory.Text = "CATEGORY";
            this.lblCategory.UseMnemonic = false;
            this.lblCategory.Name = "lblCategory";
            // 
            // pnlCategory
            // 
            this.pnlCategory.Controls.Add(this.txtCategory);
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCategory.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCategory.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlCategory.Size = new System.Drawing.Size(310, 36);
            this.pnlCategory.Name = "pnlCategory";
            // 
            // txtCategory
            // 
            this.txtCategory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCategory.TabStop = false;
            this.txtCategory.WordWrap = true;
            this.txtCategory.Name = "txtCategory";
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
            this.pnlCustomer.Controls.Add(this.txtCustomer);
            this.pnlCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCustomer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCustomer.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlCustomer.Size = new System.Drawing.Size(310, 36);
            this.pnlCustomer.Name = "pnlCustomer";
            // 
            // txtCustomer
            // 
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtCustomer.TabStop = false;
            this.txtCustomer.WordWrap = true;
            this.txtCustomer.Name = "txtCustomer";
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
            this.lblSubject.Text = "SUBJECT";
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
            this.txtSubject.TabStop = false;
            this.txtSubject.WordWrap = true;
            this.txtSubject.Name = "txtSubject";
            // 
            // flowRating
            // 
            this.flowRating.Controls.Add(this.lblRating);
            this.flowRating.Controls.Add(this.ratingStars);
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
            this.lblRating.Text = "RATING";
            this.lblRating.UseMnemonic = false;
            this.lblRating.Name = "lblRating";
            // 
            // ratingStars
            // 
            this.ratingStars.Size = new System.Drawing.Size(220, 30);
            this.ratingStars.Margin = new System.Windows.Forms.Padding(0);
            this.ratingStars.Name = "ratingStars";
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
            this.lblMessage.Text = "MESSAGE";
            this.lblMessage.UseMnemonic = false;
            this.lblMessage.Name = "lblMessage";
            // 
            // pnlMessage
            // 
            this.pnlMessage.Controls.Add(this.txtMessage);
            this.pnlMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlMessage.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMessage.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlMessage.Size = new System.Drawing.Size(638, 90);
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
            this.txtMessage.TabStop = true;
            this.txtMessage.WordWrap = true;
            this.txtMessage.Name = "txtMessage";
            // 
            // lblManagement
            // 
            this.lblManagement.AutoSize = true;
            this.lblManagement.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(125)))), ((int)(((byte)(90)))));
            this.lblManagement.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.lblManagement.Text = "MANAGEMENT";
            this.lblManagement.UseMnemonic = false;
            this.lblManagement.Name = "lblManagement";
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
            this.cboStatus.Items.AddRange(new object[] { "Open", "In Progress", "Resolved", "Closed" });
            this.cboStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboStatus.ItemHeight = 24;
            this.cboStatus.Name = "cboStatus";
            // 
            // flowResolution
            // 
            this.flowResolution.Controls.Add(this.lblResolution);
            this.flowResolution.Controls.Add(this.pnlResolution);
            this.flowResolution.AutoSize = true;
            this.flowResolution.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowResolution.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowResolution.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowResolution.WrapContents = false;
            this.flowResolution.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowResolution.Name = "flowResolution";
            // 
            // lblResolution
            // 
            this.lblResolution.AutoSize = true;
            this.lblResolution.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblResolution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblResolution.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblResolution.Text = "RESOLUTION / RESPONSE NOTES";
            this.lblResolution.UseMnemonic = false;
            this.lblResolution.Name = "lblResolution";
            // 
            // pnlResolution
            // 
            this.pnlResolution.Controls.Add(this.txtResolution);
            this.pnlResolution.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlResolution.Margin = new System.Windows.Forms.Padding(0);
            this.pnlResolution.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlResolution.Size = new System.Drawing.Size(638, 84);
            this.pnlResolution.Name = "pnlResolution";
            // 
            // txtResolution
            // 
            this.txtResolution.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtResolution.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtResolution.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtResolution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtResolution.Multiline = true;
            this.txtResolution.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResolution.AcceptsReturn = true;
            this.txtResolution.MaxLength = 4000;
            this.txtResolution.Name = "txtResolution";
            // 
            // flowInternalNotes
            // 
            this.flowInternalNotes.Controls.Add(this.lblInternalNotes);
            this.flowInternalNotes.Controls.Add(this.pnlInternalNotes);
            this.flowInternalNotes.AutoSize = true;
            this.flowInternalNotes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowInternalNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowInternalNotes.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowInternalNotes.WrapContents = false;
            this.flowInternalNotes.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowInternalNotes.Name = "flowInternalNotes";
            // 
            // lblInternalNotes
            // 
            this.lblInternalNotes.AutoSize = true;
            this.lblInternalNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblInternalNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblInternalNotes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblInternalNotes.Text = "INTERNAL NOTES SO FAR";
            this.lblInternalNotes.UseMnemonic = false;
            this.lblInternalNotes.Name = "lblInternalNotes";
            // 
            // pnlInternalNotes
            // 
            this.pnlInternalNotes.Controls.Add(this.txtInternalNotes);
            this.pnlInternalNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlInternalNotes.Margin = new System.Windows.Forms.Padding(0);
            this.pnlInternalNotes.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlInternalNotes.Size = new System.Drawing.Size(638, 70);
            this.pnlInternalNotes.Name = "pnlInternalNotes";
            // 
            // txtInternalNotes
            // 
            this.txtInternalNotes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInternalNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtInternalNotes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtInternalNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtInternalNotes.Multiline = true;
            this.txtInternalNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInternalNotes.TabStop = true;
            this.txtInternalNotes.WordWrap = true;
            this.txtInternalNotes.Name = "txtInternalNotes";
            // 
            // flowNewNote
            // 
            this.flowNewNote.Controls.Add(this.lblNewNote);
            this.flowNewNote.Controls.Add(this.pnlNewNote);
            this.flowNewNote.AutoSize = true;
            this.flowNewNote.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowNewNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowNewNote.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNewNote.WrapContents = false;
            this.flowNewNote.Margin = new System.Windows.Forms.Padding(0, 0, 18, 14);
            this.flowNewNote.Name = "flowNewNote";
            // 
            // lblNewNote
            // 
            this.lblNewNote.AutoSize = true;
            this.lblNewNote.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblNewNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblNewNote.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNewNote.Text = "ADD AN INTERNAL NOTE (OPTIONAL)";
            this.lblNewNote.UseMnemonic = false;
            this.lblNewNote.Name = "lblNewNote";
            // 
            // pnlNewNote
            // 
            this.pnlNewNote.Controls.Add(this.txtNewNote);
            this.pnlNewNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlNewNote.Margin = new System.Windows.Forms.Padding(0);
            this.pnlNewNote.Padding = new System.Windows.Forms.Padding(10, 8, 10, 4);
            this.pnlNewNote.Size = new System.Drawing.Size(638, 60);
            this.pnlNewNote.Name = "pnlNewNote";
            // 
            // txtNewNote
            // 
            this.txtNewNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNewNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNewNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.txtNewNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.txtNewNote.Multiline = true;
            this.txtNewNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNewNote.AcceptsReturn = true;
            this.txtNewNote.MaxLength = 1000;
            this.txtNewNote.Name = "txtNewNote";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblNote.MaximumSize = new System.Drawing.Size(638, 0);
            this.lblNote.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblNote.Text = "Complaints need resolution notes before they can be Resolved or Closed. Date Resolved is set automatically. Internal notes are for Admin and Managers only.";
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
            this.btnSave.Text = "Save Changes";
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
            this.lblTitle.Text = "Manage concern";
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // ManageConcernDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tlpFields);
            this.Controls.Add(this.flowButtons);
            this.Controls.Add(this.lblTitle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(740, 860);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 20);
            this.Text = "Manage Concern";
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.Name = "ManageConcernDialog";
            this.Load += new System.EventHandler(this.ManageConcernDialog_Load);
            this.flowButtons.ResumeLayout(false);
            this.flowButtons.PerformLayout();
            this.pnlNewNote.ResumeLayout(false);
            this.pnlNewNote.PerformLayout();
            this.flowNewNote.ResumeLayout(false);
            this.flowNewNote.PerformLayout();
            this.pnlInternalNotes.ResumeLayout(false);
            this.pnlInternalNotes.PerformLayout();
            this.flowInternalNotes.ResumeLayout(false);
            this.flowInternalNotes.PerformLayout();
            this.pnlResolution.ResumeLayout(false);
            this.pnlResolution.PerformLayout();
            this.flowResolution.ResumeLayout(false);
            this.flowResolution.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.flowStatus.ResumeLayout(false);
            this.flowStatus.PerformLayout();
            this.pnlMessage.ResumeLayout(false);
            this.pnlMessage.PerformLayout();
            this.flowMessage.ResumeLayout(false);
            this.flowMessage.PerformLayout();
            this.flowRating.ResumeLayout(false);
            this.flowRating.PerformLayout();
            this.pnlSubject.ResumeLayout(false);
            this.pnlSubject.PerformLayout();
            this.flowSubject.ResumeLayout(false);
            this.flowSubject.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowBranch.ResumeLayout(false);
            this.flowBranch.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.flowCustomer.ResumeLayout(false);
            this.flowCustomer.PerformLayout();
            this.pnlCategory.ResumeLayout(false);
            this.pnlCategory.PerformLayout();
            this.flowCategory.ResumeLayout(false);
            this.flowCategory.PerformLayout();
            this.flowBadges.ResumeLayout(false);
            this.flowBadges.PerformLayout();
            this.flowTypeStatus.ResumeLayout(false);
            this.flowTypeStatus.PerformLayout();
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.FlowLayoutPanel flowTypeStatus;
        private System.Windows.Forms.Label lblTypeStatus;
        private System.Windows.Forms.FlowLayoutPanel flowBadges;
        private BrewHaven.WinForms.Controls.PillLabel lblTypeBadge;
        private BrewHaven.WinForms.Controls.PillLabel lblStatusBadge;
        private System.Windows.Forms.FlowLayoutPanel flowCategory;
        private System.Windows.Forms.Label lblCategory;
        private BrewHaven.WinForms.Controls.InputPanel pnlCategory;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtCategory;
        private System.Windows.Forms.FlowLayoutPanel flowCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private BrewHaven.WinForms.Controls.InputPanel pnlCustomer;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtCustomer;
        private System.Windows.Forms.FlowLayoutPanel flowBranch;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtBranch;
        private System.Windows.Forms.FlowLayoutPanel flowSubject;
        private System.Windows.Forms.Label lblSubject;
        private BrewHaven.WinForms.Controls.InputPanel pnlSubject;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtSubject;
        private System.Windows.Forms.FlowLayoutPanel flowRating;
        private System.Windows.Forms.Label lblRating;
        private BrewHaven.WinForms.Controls.StarRating ratingStars;
        private System.Windows.Forms.FlowLayoutPanel flowMessage;
        private System.Windows.Forms.Label lblMessage;
        private BrewHaven.WinForms.Controls.InputPanel pnlMessage;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtMessage;
        private System.Windows.Forms.Label lblManagement;
        private System.Windows.Forms.FlowLayoutPanel flowStatus;
        private System.Windows.Forms.Label lblStatus;
        private BrewHaven.WinForms.Controls.InputPanel pnlStatus;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboStatus;
        private System.Windows.Forms.FlowLayoutPanel flowResolution;
        private System.Windows.Forms.Label lblResolution;
        private BrewHaven.WinForms.Controls.InputPanel pnlResolution;
        private System.Windows.Forms.TextBox txtResolution;
        private System.Windows.Forms.FlowLayoutPanel flowInternalNotes;
        private System.Windows.Forms.Label lblInternalNotes;
        private BrewHaven.WinForms.Controls.InputPanel pnlInternalNotes;
        private BrewHaven.WinForms.Controls.ReadOnlyTextBox txtInternalNotes;
        private System.Windows.Forms.FlowLayoutPanel flowNewNote;
        private System.Windows.Forms.Label lblNewNote;
        private BrewHaven.WinForms.Controls.InputPanel pnlNewNote;
        private System.Windows.Forms.TextBox txtNewNote;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private BrewHaven.WinForms.Controls.RoundedButton btnSave;
        private BrewHaven.WinForms.Controls.RoundedButton btnCancel;
        private System.Windows.Forms.Label lblTitle;
    }
}
