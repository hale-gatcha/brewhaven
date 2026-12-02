#nullable disable
namespace BrewHaven.WinForms.Forms.Feedback
{
    partial class ConcernMonitorForm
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
            this.pnlScroller = new System.Windows.Forms.Panel();
            this.tlpContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblNotice = new System.Windows.Forms.Label();
            this.flowCards = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTotalCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowTotalCard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlOpenCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowOpenCard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblOpenCaption = new System.Windows.Forms.Label();
            this.lblOpen = new System.Windows.Forms.Label();
            this.pnlInProgressCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowInProgressCard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblInProgressCaption = new System.Windows.Forms.Label();
            this.lblInProgress = new System.Windows.Forms.Label();
            this.pnlDoneCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowDoneCard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDoneCaption = new System.Windows.Forms.Label();
            this.lblDone = new System.Windows.Forms.Label();
            this.pnlRatingCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowRatingCard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRatingCaption = new System.Windows.Forms.Label();
            this.lblAvgRating = new System.Windows.Forms.Label();
            this.pnlRateCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowRateCard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRateCaption = new System.Windows.Forms.Label();
            this.lblResolutionRate = new System.Windows.Forms.Label();
            this.pnlDaysCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowDaysCard = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDaysCaption = new System.Windows.Forms.Label();
            this.lblAvgDays = new System.Windows.Forms.Label();
            this.pnlCategoryCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvCategory = new System.Windows.Forms.DataGridView();
            this.colBar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCategoryHeader = new System.Windows.Forms.Panel();
            this.lblCategorySub = new System.Windows.Forms.Label();
            this.lblCategoryTitle = new System.Windows.Forms.Label();
            this.pnlTopCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvTopComplaints = new System.Windows.Forms.DataGridView();
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.lblTopSub = new System.Windows.Forms.Label();
            this.lblTopTitle = new System.Windows.Forms.Label();
            this.pnlRatingCatCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvRatingCategory = new System.Windows.Forms.DataGridView();
            this.pnlRatingCatHeader = new System.Windows.Forms.Panel();
            this.lblRatingCatSub = new System.Windows.Forms.Label();
            this.lblRatingCatTitle = new System.Windows.Forms.Label();
            this.pnlRatingBranchCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvRatingBranch = new System.Windows.Forms.DataGridView();
            this.pnlRatingBranchHeader = new System.Windows.Forms.Panel();
            this.lblRatingBranchSub = new System.Windows.Forms.Label();
            this.lblRatingBranchTitle = new System.Windows.Forms.Label();
            this.pnlAttentionCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvNeedsAttention = new System.Windows.Forms.DataGridView();
            this.colAttentionView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlAttentionHeader = new System.Windows.Forms.Panel();
            this.lblAttentionSub = new System.Windows.Forms.Label();
            this.lblAttentionTitle = new System.Windows.Forms.Label();
            this.pnlTrendCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvTrend = new System.Windows.Forms.DataGridView();
            this.pnlTrendHeader = new System.Windows.Forms.Panel();
            this.lblTrendSub = new System.Windows.Forms.Label();
            this.lblTrendTitle = new System.Windows.Forms.Label();
            this.pnlConcernsCard = new BrewHaven.WinForms.Controls.CardPanel();
            this.dgvConcerns = new System.Windows.Forms.DataGridView();
            this.colConcernsView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlConcernsHeader = new System.Windows.Forms.Panel();
            this.lblConcernsSub = new System.Windows.Forms.Label();
            this.lblConcernsTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new BrewHaven.WinForms.Controls.CardPanel();
            this.flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblBranch = new System.Windows.Forms.Label();
            this.pnlBranch = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboBranch = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.pnlType = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboType = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategory = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboCategory = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.lblTrend = new System.Windows.Forms.Label();
            this.pnlTrend = new BrewHaven.WinForms.Controls.InputPanel();
            this.cboTrend = new BrewHaven.WinForms.Controls.ThemedComboBox();
            this.btnRefresh = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnExport = new BrewHaven.WinForms.Controls.RoundedButton();
            this.btnPrint = new BrewHaven.WinForms.Controls.RoundedButton();
            this.pnlScroller.SuspendLayout();
            this.tlpContent.SuspendLayout();
            this.flowCards.SuspendLayout();
            this.pnlTotalCard.SuspendLayout();
            this.flowTotalCard.SuspendLayout();
            this.pnlOpenCard.SuspendLayout();
            this.flowOpenCard.SuspendLayout();
            this.pnlInProgressCard.SuspendLayout();
            this.flowInProgressCard.SuspendLayout();
            this.pnlDoneCard.SuspendLayout();
            this.flowDoneCard.SuspendLayout();
            this.pnlRatingCard.SuspendLayout();
            this.flowRatingCard.SuspendLayout();
            this.pnlRateCard.SuspendLayout();
            this.flowRateCard.SuspendLayout();
            this.pnlDaysCard.SuspendLayout();
            this.flowDaysCard.SuspendLayout();
            this.pnlCategoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategory)).BeginInit();
            this.pnlCategoryHeader.SuspendLayout();
            this.pnlTopCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopComplaints)).BeginInit();
            this.pnlTopHeader.SuspendLayout();
            this.pnlRatingCatCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatingCategory)).BeginInit();
            this.pnlRatingCatHeader.SuspendLayout();
            this.pnlRatingBranchCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatingBranch)).BeginInit();
            this.pnlRatingBranchHeader.SuspendLayout();
            this.pnlAttentionCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNeedsAttention)).BeginInit();
            this.pnlAttentionHeader.SuspendLayout();
            this.pnlTrendCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrend)).BeginInit();
            this.pnlTrendHeader.SuspendLayout();
            this.pnlConcernsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConcerns)).BeginInit();
            this.pnlConcernsHeader.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.flowToolbar.SuspendLayout();
            this.pnlBranch.SuspendLayout();
            this.pnlType.SuspendLayout();
            this.pnlCategory.SuspendLayout();
            this.pnlTrend.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScroller
            // 
            this.pnlScroller.Controls.Add(this.tlpContent);
            this.pnlScroller.AutoScroll = true;
            this.pnlScroller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlScroller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroller.Padding = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.pnlScroller.Name = "pnlScroller";
            // 
            // tlpContent
            // 
            this.tlpContent.ColumnCount = 2;
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContent.Controls.Add(this.lblNotice, 0, 0);
            this.tlpContent.Controls.Add(this.flowCards, 0, 1);
            this.tlpContent.Controls.Add(this.pnlCategoryCard, 0, 2);
            this.tlpContent.Controls.Add(this.pnlTopCard, 1, 2);
            this.tlpContent.Controls.Add(this.pnlRatingCatCard, 0, 3);
            this.tlpContent.Controls.Add(this.pnlRatingBranchCard, 1, 3);
            this.tlpContent.Controls.Add(this.pnlAttentionCard, 0, 4);
            this.tlpContent.Controls.Add(this.pnlTrendCard, 0, 5);
            this.tlpContent.Controls.Add(this.pnlConcernsCard, 0, 6);
            this.tlpContent.RowCount = 7;
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpContent.SetColumnSpan(this.lblNotice, 2);
            this.tlpContent.SetColumnSpan(this.flowCards, 2);
            this.tlpContent.SetColumnSpan(this.pnlAttentionCard, 2);
            this.tlpContent.SetColumnSpan(this.pnlTrendCard, 2);
            this.tlpContent.SetColumnSpan(this.pnlConcernsCard, 2);
            this.tlpContent.AutoSize = true;
            this.tlpContent.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.tlpContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpContent.Name = "tlpContent";
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(58)))), ((int)(((byte)(36)))));
            this.lblNotice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblNotice.Text = "";
            this.lblNotice.UseMnemonic = false;
            this.lblNotice.Visible = false;
            this.lblNotice.Name = "lblNotice";
            // 
            // flowCards
            // 
            this.flowCards.Controls.Add(this.pnlTotalCard);
            this.flowCards.Controls.Add(this.pnlOpenCard);
            this.flowCards.Controls.Add(this.pnlInProgressCard);
            this.flowCards.Controls.Add(this.pnlDoneCard);
            this.flowCards.Controls.Add(this.pnlRatingCard);
            this.flowCards.Controls.Add(this.pnlRateCard);
            this.flowCards.Controls.Add(this.pnlDaysCard);
            this.flowCards.AutoSize = true;
            this.flowCards.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCards.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.flowCards.Name = "flowCards";
            // 
            // pnlTotalCard
            // 
            this.pnlTotalCard.Controls.Add(this.flowTotalCard);
            this.pnlTotalCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTotalCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.pnlTotalCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlTotalCard.Size = new System.Drawing.Size(176, 86);
            this.pnlTotalCard.Name = "pnlTotalCard";
            // 
            // flowTotalCard
            // 
            this.flowTotalCard.Controls.Add(this.lblTotalCaption);
            this.flowTotalCard.Controls.Add(this.lblTotal);
            this.flowTotalCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowTotalCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowTotalCard.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTotalCard.WrapContents = false;
            this.flowTotalCard.Name = "flowTotalCard";
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTotalCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalCaption.Text = "TOTAL CONCERNS";
            this.lblTotalCaption.UseMnemonic = false;
            this.lblTotalCaption.Name = "lblTotalCaption";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblTotal.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblTotal.Text = "-";
            this.lblTotal.UseMnemonic = false;
            this.lblTotal.Name = "lblTotal";
            // 
            // pnlOpenCard
            // 
            this.pnlOpenCard.Controls.Add(this.flowOpenCard);
            this.pnlOpenCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlOpenCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.pnlOpenCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlOpenCard.Size = new System.Drawing.Size(176, 86);
            this.pnlOpenCard.Name = "pnlOpenCard";
            // 
            // flowOpenCard
            // 
            this.flowOpenCard.Controls.Add(this.lblOpenCaption);
            this.flowOpenCard.Controls.Add(this.lblOpen);
            this.flowOpenCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowOpenCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowOpenCard.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowOpenCard.WrapContents = false;
            this.flowOpenCard.Name = "flowOpenCard";
            // 
            // lblOpenCaption
            // 
            this.lblOpenCaption.AutoSize = true;
            this.lblOpenCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblOpenCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblOpenCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblOpenCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblOpenCaption.Text = "OPEN";
            this.lblOpenCaption.UseMnemonic = false;
            this.lblOpenCaption.Name = "lblOpenCaption";
            // 
            // lblOpen
            // 
            this.lblOpen.AutoSize = true;
            this.lblOpen.BackColor = System.Drawing.Color.Transparent;
            this.lblOpen.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblOpen.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblOpen.Text = "-";
            this.lblOpen.UseMnemonic = false;
            this.lblOpen.Name = "lblOpen";
            // 
            // pnlInProgressCard
            // 
            this.pnlInProgressCard.Controls.Add(this.flowInProgressCard);
            this.pnlInProgressCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlInProgressCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.pnlInProgressCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlInProgressCard.Size = new System.Drawing.Size(176, 86);
            this.pnlInProgressCard.Name = "pnlInProgressCard";
            // 
            // flowInProgressCard
            // 
            this.flowInProgressCard.Controls.Add(this.lblInProgressCaption);
            this.flowInProgressCard.Controls.Add(this.lblInProgress);
            this.flowInProgressCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowInProgressCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowInProgressCard.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowInProgressCard.WrapContents = false;
            this.flowInProgressCard.Name = "flowInProgressCard";
            // 
            // lblInProgressCaption
            // 
            this.lblInProgressCaption.AutoSize = true;
            this.lblInProgressCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblInProgressCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblInProgressCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblInProgressCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblInProgressCaption.Text = "IN PROGRESS";
            this.lblInProgressCaption.UseMnemonic = false;
            this.lblInProgressCaption.Name = "lblInProgressCaption";
            // 
            // lblInProgress
            // 
            this.lblInProgress.AutoSize = true;
            this.lblInProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblInProgress.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblInProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblInProgress.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblInProgress.Text = "-";
            this.lblInProgress.UseMnemonic = false;
            this.lblInProgress.Name = "lblInProgress";
            // 
            // pnlDoneCard
            // 
            this.pnlDoneCard.Controls.Add(this.flowDoneCard);
            this.pnlDoneCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlDoneCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.pnlDoneCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlDoneCard.Size = new System.Drawing.Size(176, 86);
            this.pnlDoneCard.Name = "pnlDoneCard";
            // 
            // flowDoneCard
            // 
            this.flowDoneCard.Controls.Add(this.lblDoneCaption);
            this.flowDoneCard.Controls.Add(this.lblDone);
            this.flowDoneCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowDoneCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowDoneCard.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDoneCard.WrapContents = false;
            this.flowDoneCard.Name = "flowDoneCard";
            // 
            // lblDoneCaption
            // 
            this.lblDoneCaption.AutoSize = true;
            this.lblDoneCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblDoneCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDoneCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDoneCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblDoneCaption.Text = "RESOLVED / CLOSED";
            this.lblDoneCaption.UseMnemonic = false;
            this.lblDoneCaption.Name = "lblDoneCaption";
            // 
            // lblDone
            // 
            this.lblDone.AutoSize = true;
            this.lblDone.BackColor = System.Drawing.Color.Transparent;
            this.lblDone.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblDone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblDone.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblDone.Text = "-";
            this.lblDone.UseMnemonic = false;
            this.lblDone.Name = "lblDone";
            // 
            // pnlRatingCard
            // 
            this.pnlRatingCard.Controls.Add(this.flowRatingCard);
            this.pnlRatingCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRatingCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.pnlRatingCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlRatingCard.Size = new System.Drawing.Size(176, 86);
            this.pnlRatingCard.Name = "pnlRatingCard";
            // 
            // flowRatingCard
            // 
            this.flowRatingCard.Controls.Add(this.lblRatingCaption);
            this.flowRatingCard.Controls.Add(this.lblAvgRating);
            this.flowRatingCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowRatingCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRatingCard.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRatingCard.WrapContents = false;
            this.flowRatingCard.Name = "flowRatingCard";
            // 
            // lblRatingCaption
            // 
            this.lblRatingCaption.AutoSize = true;
            this.lblRatingCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblRatingCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblRatingCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRatingCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblRatingCaption.Text = "AVERAGE RATING";
            this.lblRatingCaption.UseMnemonic = false;
            this.lblRatingCaption.Name = "lblRatingCaption";
            // 
            // lblAvgRating
            // 
            this.lblAvgRating.AutoSize = true;
            this.lblAvgRating.BackColor = System.Drawing.Color.Transparent;
            this.lblAvgRating.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblAvgRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblAvgRating.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblAvgRating.Text = "-";
            this.lblAvgRating.UseMnemonic = false;
            this.lblAvgRating.Name = "lblAvgRating";
            // 
            // pnlRateCard
            // 
            this.pnlRateCard.Controls.Add(this.flowRateCard);
            this.pnlRateCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRateCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.pnlRateCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlRateCard.Size = new System.Drawing.Size(176, 86);
            this.pnlRateCard.Name = "pnlRateCard";
            // 
            // flowRateCard
            // 
            this.flowRateCard.Controls.Add(this.lblRateCaption);
            this.flowRateCard.Controls.Add(this.lblResolutionRate);
            this.flowRateCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowRateCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowRateCard.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowRateCard.WrapContents = false;
            this.flowRateCard.Name = "flowRateCard";
            // 
            // lblRateCaption
            // 
            this.lblRateCaption.AutoSize = true;
            this.lblRateCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblRateCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblRateCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRateCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblRateCaption.Text = "RESOLUTION RATE";
            this.lblRateCaption.UseMnemonic = false;
            this.lblRateCaption.Name = "lblRateCaption";
            // 
            // lblResolutionRate
            // 
            this.lblResolutionRate.AutoSize = true;
            this.lblResolutionRate.BackColor = System.Drawing.Color.Transparent;
            this.lblResolutionRate.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblResolutionRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblResolutionRate.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblResolutionRate.Text = "-";
            this.lblResolutionRate.UseMnemonic = false;
            this.lblResolutionRate.Name = "lblResolutionRate";
            // 
            // pnlDaysCard
            // 
            this.pnlDaysCard.Controls.Add(this.flowDaysCard);
            this.pnlDaysCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlDaysCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            this.pnlDaysCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlDaysCard.Size = new System.Drawing.Size(176, 86);
            this.pnlDaysCard.Name = "pnlDaysCard";
            // 
            // flowDaysCard
            // 
            this.flowDaysCard.Controls.Add(this.lblDaysCaption);
            this.flowDaysCard.Controls.Add(this.lblAvgDays);
            this.flowDaysCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowDaysCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowDaysCard.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowDaysCard.WrapContents = false;
            this.flowDaysCard.Name = "flowDaysCard";
            // 
            // lblDaysCaption
            // 
            this.lblDaysCaption.AutoSize = true;
            this.lblDaysCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblDaysCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblDaysCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblDaysCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblDaysCaption.Text = "AVG RESOLUTION TIME";
            this.lblDaysCaption.UseMnemonic = false;
            this.lblDaysCaption.Name = "lblDaysCaption";
            // 
            // lblAvgDays
            // 
            this.lblAvgDays.AutoSize = true;
            this.lblAvgDays.BackColor = System.Drawing.Color.Transparent;
            this.lblAvgDays.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblAvgDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(41)))), ((int)(((byte)(11)))));
            this.lblAvgDays.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblAvgDays.Text = "-";
            this.lblAvgDays.UseMnemonic = false;
            this.lblAvgDays.Name = "lblAvgDays";
            // 
            // pnlCategoryCard
            // 
            this.pnlCategoryCard.Controls.Add(this.dgvCategory);
            this.pnlCategoryCard.Controls.Add(this.pnlCategoryHeader);
            this.pnlCategoryCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCategoryCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCategoryCard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 14);
            this.pnlCategoryCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlCategoryCard.Size = new System.Drawing.Size(500, 300);
            this.pnlCategoryCard.Name = "pnlCategoryCard";
            // 
            // dgvCategory
            // 
            this.dgvCategory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colBar });
            this.dgvCategory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvCategory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCategory.AllowUserToAddRows = false;
            this.dgvCategory.AllowUserToDeleteRows = false;
            this.dgvCategory.ReadOnly = true;
            this.dgvCategory.RowHeadersVisible = false;
            this.dgvCategory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategory.MultiSelect = false;
            this.dgvCategory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategory.Name = "dgvCategory";
            this.dgvCategory.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.DgvCategory_CellPainting);
            this.dgvCategory.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // colBar
            // 
            this.colBar.FillWeight = 140F;
            this.colBar.HeaderText = "SHARE";
            this.colBar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBar.Tag = "skip-export";
            this.colBar.Name = "colBar";
            // 
            // pnlCategoryHeader
            // 
            this.pnlCategoryHeader.Controls.Add(this.lblCategorySub);
            this.pnlCategoryHeader.Controls.Add(this.lblCategoryTitle);
            this.pnlCategoryHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCategoryHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCategoryHeader.Size = new System.Drawing.Size(300, 46);
            this.pnlCategoryHeader.Name = "pnlCategoryHeader";
            // 
            // lblCategorySub
            // 
            this.lblCategorySub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblCategorySub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCategorySub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCategorySub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCategorySub.Size = new System.Drawing.Size(300, 20);
            this.lblCategorySub.Text = "Where most concerns come from (share of all concerns)";
            this.lblCategorySub.UseMnemonic = false;
            this.lblCategorySub.Name = "lblCategorySub";
            // 
            // lblCategoryTitle
            // 
            this.lblCategoryTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblCategoryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCategoryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblCategoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblCategoryTitle.Size = new System.Drawing.Size(300, 26);
            this.lblCategoryTitle.Text = "Concerns per category";
            this.lblCategoryTitle.UseMnemonic = false;
            this.lblCategoryTitle.Name = "lblCategoryTitle";
            // 
            // pnlTopCard
            // 
            this.pnlTopCard.Controls.Add(this.dgvTopComplaints);
            this.pnlTopCard.Controls.Add(this.pnlTopHeader);
            this.pnlTopCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTopCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTopCard.Margin = new System.Windows.Forms.Padding(8, 0, 0, 14);
            this.pnlTopCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlTopCard.Size = new System.Drawing.Size(500, 300);
            this.pnlTopCard.Name = "pnlTopCard";
            // 
            // dgvTopComplaints
            // 
            this.dgvTopComplaints.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvTopComplaints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopComplaints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopComplaints.AllowUserToAddRows = false;
            this.dgvTopComplaints.AllowUserToDeleteRows = false;
            this.dgvTopComplaints.ReadOnly = true;
            this.dgvTopComplaints.RowHeadersVisible = false;
            this.dgvTopComplaints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopComplaints.MultiSelect = false;
            this.dgvTopComplaints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopComplaints.Name = "dgvTopComplaints";
            this.dgvTopComplaints.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.Controls.Add(this.lblTopSub);
            this.pnlTopHeader.Controls.Add(this.lblTopTitle);
            this.pnlTopHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Size = new System.Drawing.Size(300, 46);
            this.pnlTopHeader.Name = "pnlTopHeader";
            // 
            // lblTopSub
            // 
            this.lblTopSub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblTopSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTopSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTopSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTopSub.Size = new System.Drawing.Size(300, 20);
            this.lblTopSub.Text = "Fix these first";
            this.lblTopSub.UseMnemonic = false;
            this.lblTopSub.Name = "lblTopSub";
            // 
            // lblTopTitle
            // 
            this.lblTopTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblTopTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTopTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTopTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTopTitle.Size = new System.Drawing.Size(300, 26);
            this.lblTopTitle.Text = "Top 5 recurring complaint categories";
            this.lblTopTitle.UseMnemonic = false;
            this.lblTopTitle.Name = "lblTopTitle";
            // 
            // pnlRatingCatCard
            // 
            this.pnlRatingCatCard.Controls.Add(this.dgvRatingCategory);
            this.pnlRatingCatCard.Controls.Add(this.pnlRatingCatHeader);
            this.pnlRatingCatCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRatingCatCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRatingCatCard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 14);
            this.pnlRatingCatCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlRatingCatCard.Size = new System.Drawing.Size(500, 270);
            this.pnlRatingCatCard.Name = "pnlRatingCatCard";
            // 
            // dgvRatingCategory
            // 
            this.dgvRatingCategory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvRatingCategory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRatingCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRatingCategory.AllowUserToAddRows = false;
            this.dgvRatingCategory.AllowUserToDeleteRows = false;
            this.dgvRatingCategory.ReadOnly = true;
            this.dgvRatingCategory.RowHeadersVisible = false;
            this.dgvRatingCategory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRatingCategory.MultiSelect = false;
            this.dgvRatingCategory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRatingCategory.Name = "dgvRatingCategory";
            this.dgvRatingCategory.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // pnlRatingCatHeader
            // 
            this.pnlRatingCatHeader.Controls.Add(this.lblRatingCatSub);
            this.pnlRatingCatHeader.Controls.Add(this.lblRatingCatTitle);
            this.pnlRatingCatHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRatingCatHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRatingCatHeader.Size = new System.Drawing.Size(300, 46);
            this.pnlRatingCatHeader.Name = "pnlRatingCatHeader";
            // 
            // lblRatingCatSub
            // 
            this.lblRatingCatSub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblRatingCatSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatingCatSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRatingCatSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRatingCatSub.Size = new System.Drawing.Size(300, 20);
            this.lblRatingCatSub.Text = "Feedback ratings, lowest first";
            this.lblRatingCatSub.UseMnemonic = false;
            this.lblRatingCatSub.Name = "lblRatingCatSub";
            // 
            // lblRatingCatTitle
            // 
            this.lblRatingCatTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblRatingCatTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatingCatTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblRatingCatTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblRatingCatTitle.Size = new System.Drawing.Size(300, 26);
            this.lblRatingCatTitle.Text = "Average rating per category";
            this.lblRatingCatTitle.UseMnemonic = false;
            this.lblRatingCatTitle.Name = "lblRatingCatTitle";
            // 
            // pnlRatingBranchCard
            // 
            this.pnlRatingBranchCard.Controls.Add(this.dgvRatingBranch);
            this.pnlRatingBranchCard.Controls.Add(this.pnlRatingBranchHeader);
            this.pnlRatingBranchCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRatingBranchCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRatingBranchCard.Margin = new System.Windows.Forms.Padding(8, 0, 0, 14);
            this.pnlRatingBranchCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlRatingBranchCard.Size = new System.Drawing.Size(500, 270);
            this.pnlRatingBranchCard.Name = "pnlRatingBranchCard";
            // 
            // dgvRatingBranch
            // 
            this.dgvRatingBranch.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvRatingBranch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRatingBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRatingBranch.AllowUserToAddRows = false;
            this.dgvRatingBranch.AllowUserToDeleteRows = false;
            this.dgvRatingBranch.ReadOnly = true;
            this.dgvRatingBranch.RowHeadersVisible = false;
            this.dgvRatingBranch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRatingBranch.MultiSelect = false;
            this.dgvRatingBranch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRatingBranch.Name = "dgvRatingBranch";
            this.dgvRatingBranch.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // pnlRatingBranchHeader
            // 
            this.pnlRatingBranchHeader.Controls.Add(this.lblRatingBranchSub);
            this.pnlRatingBranchHeader.Controls.Add(this.lblRatingBranchTitle);
            this.pnlRatingBranchHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlRatingBranchHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRatingBranchHeader.Size = new System.Drawing.Size(300, 46);
            this.pnlRatingBranchHeader.Name = "pnlRatingBranchHeader";
            // 
            // lblRatingBranchSub
            // 
            this.lblRatingBranchSub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblRatingBranchSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatingBranchSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRatingBranchSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblRatingBranchSub.Size = new System.Drawing.Size(300, 20);
            this.lblRatingBranchSub.Text = "Ratings and open complaints by branch";
            this.lblRatingBranchSub.UseMnemonic = false;
            this.lblRatingBranchSub.Name = "lblRatingBranchSub";
            // 
            // lblRatingBranchTitle
            // 
            this.lblRatingBranchTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblRatingBranchTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRatingBranchTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblRatingBranchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblRatingBranchTitle.Size = new System.Drawing.Size(300, 26);
            this.lblRatingBranchTitle.Text = "Average rating per branch";
            this.lblRatingBranchTitle.UseMnemonic = false;
            this.lblRatingBranchTitle.Name = "lblRatingBranchTitle";
            // 
            // pnlAttentionCard
            // 
            this.pnlAttentionCard.Controls.Add(this.dgvNeedsAttention);
            this.pnlAttentionCard.Controls.Add(this.pnlAttentionHeader);
            this.pnlAttentionCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAttentionCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlAttentionCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlAttentionCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlAttentionCard.Size = new System.Drawing.Size(500, 260);
            this.pnlAttentionCard.Name = "pnlAttentionCard";
            // 
            // dgvNeedsAttention
            // 
            this.dgvNeedsAttention.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colAttentionView });
            this.dgvNeedsAttention.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvNeedsAttention.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNeedsAttention.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNeedsAttention.AllowUserToAddRows = false;
            this.dgvNeedsAttention.AllowUserToDeleteRows = false;
            this.dgvNeedsAttention.ReadOnly = true;
            this.dgvNeedsAttention.RowHeadersVisible = false;
            this.dgvNeedsAttention.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNeedsAttention.MultiSelect = false;
            this.dgvNeedsAttention.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNeedsAttention.Name = "dgvNeedsAttention";
            this.dgvNeedsAttention.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ConcernGrid_CellClick);
            this.dgvNeedsAttention.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ConcernGrid_CellDoubleClick);
            this.dgvNeedsAttention.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // colAttentionView
            // 
            this.colAttentionView.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAttentionView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colAttentionView.HeaderText = "";
            this.colAttentionView.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colAttentionView.Tag = "Secondary";
            this.colAttentionView.Text = "View";
            this.colAttentionView.UseColumnTextForButtonValue = true;
            this.colAttentionView.Width = 76;
            this.colAttentionView.Name = "colAttentionView";
            // 
            // pnlAttentionHeader
            // 
            this.pnlAttentionHeader.Controls.Add(this.lblAttentionSub);
            this.pnlAttentionHeader.Controls.Add(this.lblAttentionTitle);
            this.pnlAttentionHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlAttentionHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAttentionHeader.Size = new System.Drawing.Size(300, 46);
            this.pnlAttentionHeader.Name = "pnlAttentionHeader";
            // 
            // lblAttentionSub
            // 
            this.lblAttentionSub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblAttentionSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAttentionSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAttentionSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblAttentionSub.Size = new System.Drawing.Size(300, 20);
            this.lblAttentionSub.Text = "Open or In Progress concerns submitted more than 3 days ago (any date)";
            this.lblAttentionSub.UseMnemonic = false;
            this.lblAttentionSub.Name = "lblAttentionSub";
            // 
            // lblAttentionTitle
            // 
            this.lblAttentionTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblAttentionTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAttentionTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblAttentionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblAttentionTitle.Size = new System.Drawing.Size(300, 26);
            this.lblAttentionTitle.Text = "Needs attention";
            this.lblAttentionTitle.UseMnemonic = false;
            this.lblAttentionTitle.Name = "lblAttentionTitle";
            // 
            // pnlTrendCard
            // 
            this.pnlTrendCard.Controls.Add(this.dgvTrend);
            this.pnlTrendCard.Controls.Add(this.pnlTrendHeader);
            this.pnlTrendCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTrendCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTrendCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlTrendCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlTrendCard.Size = new System.Drawing.Size(500, 260);
            this.pnlTrendCard.Name = "pnlTrendCard";
            // 
            // dgvTrend
            // 
            this.dgvTrend.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvTrend.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTrend.AllowUserToAddRows = false;
            this.dgvTrend.AllowUserToDeleteRows = false;
            this.dgvTrend.ReadOnly = true;
            this.dgvTrend.RowHeadersVisible = false;
            this.dgvTrend.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrend.MultiSelect = false;
            this.dgvTrend.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTrend.Name = "dgvTrend";
            this.dgvTrend.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // pnlTrendHeader
            // 
            this.pnlTrendHeader.Controls.Add(this.lblTrendSub);
            this.pnlTrendHeader.Controls.Add(this.lblTrendTitle);
            this.pnlTrendHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTrendHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTrendHeader.Size = new System.Drawing.Size(300, 46);
            this.pnlTrendHeader.Name = "pnlTrendHeader";
            // 
            // lblTrendSub
            // 
            this.lblTrendSub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblTrendSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrendSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTrendSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTrendSub.Size = new System.Drawing.Size(300, 20);
            this.lblTrendSub.Text = "Feedback, inquiries and complaints per week or month";
            this.lblTrendSub.UseMnemonic = false;
            this.lblTrendSub.Name = "lblTrendSub";
            // 
            // lblTrendTitle
            // 
            this.lblTrendTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblTrendTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrendTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblTrendTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblTrendTitle.Size = new System.Drawing.Size(300, 26);
            this.lblTrendTitle.Text = "Trend";
            this.lblTrendTitle.UseMnemonic = false;
            this.lblTrendTitle.Name = "lblTrendTitle";
            // 
            // pnlConcernsCard
            // 
            this.pnlConcernsCard.Controls.Add(this.dgvConcerns);
            this.pnlConcernsCard.Controls.Add(this.pnlConcernsHeader);
            this.pnlConcernsCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlConcernsCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlConcernsCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlConcernsCard.Padding = new System.Windows.Forms.Padding(14);
            this.pnlConcernsCard.Size = new System.Drawing.Size(500, 400);
            this.pnlConcernsCard.Name = "pnlConcernsCard";
            // 
            // dgvConcerns
            // 
            this.dgvConcerns.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colConcernsView });
            this.dgvConcerns.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.dgvConcerns.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvConcerns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConcerns.AllowUserToAddRows = false;
            this.dgvConcerns.AllowUserToDeleteRows = false;
            this.dgvConcerns.ReadOnly = true;
            this.dgvConcerns.RowHeadersVisible = false;
            this.dgvConcerns.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConcerns.MultiSelect = false;
            this.dgvConcerns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConcerns.Name = "dgvConcerns";
            this.dgvConcerns.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ConcernGrid_CellClick);
            this.dgvConcerns.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ConcernGrid_CellDoubleClick);
            this.dgvConcerns.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.Grid_DataBindingComplete);
            // 
            // colConcernsView
            // 
            this.colConcernsView.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colConcernsView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colConcernsView.HeaderText = "";
            this.colConcernsView.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colConcernsView.Tag = "Secondary";
            this.colConcernsView.Text = "View";
            this.colConcernsView.UseColumnTextForButtonValue = true;
            this.colConcernsView.Width = 76;
            this.colConcernsView.Name = "colConcernsView";
            // 
            // pnlConcernsHeader
            // 
            this.pnlConcernsHeader.Controls.Add(this.lblConcernsSub);
            this.pnlConcernsHeader.Controls.Add(this.lblConcernsTitle);
            this.pnlConcernsHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlConcernsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConcernsHeader.Size = new System.Drawing.Size(300, 46);
            this.pnlConcernsHeader.Name = "pnlConcernsHeader";
            // 
            // lblConcernsSub
            // 
            this.lblConcernsSub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblConcernsSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConcernsSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblConcernsSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblConcernsSub.Size = new System.Drawing.Size(300, 20);
            this.lblConcernsSub.Text = "Read-only list for the filters above (double-click or View for details)";
            this.lblConcernsSub.UseMnemonic = false;
            this.lblConcernsSub.Name = "lblConcernsSub";
            // 
            // lblConcernsTitle
            // 
            this.lblConcernsTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.lblConcernsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConcernsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblConcernsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblConcernsTitle.Size = new System.Drawing.Size(300, 26);
            this.lblConcernsTitle.Text = "All concerns";
            this.lblConcernsTitle.UseMnemonic = false;
            this.lblConcernsTitle.Name = "lblConcernsTitle";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.flowToolbar);
            this.pnlToolbar.AutoSize = true;
            this.pnlToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(12);
            this.pnlToolbar.MinimumSize = new System.Drawing.Size(0, 64);
            this.pnlToolbar.Name = "pnlToolbar";
            // 
            // flowToolbar
            // 
            this.flowToolbar.Controls.Add(this.lblFrom);
            this.flowToolbar.Controls.Add(this.dtpFrom);
            this.flowToolbar.Controls.Add(this.lblTo);
            this.flowToolbar.Controls.Add(this.dtpTo);
            this.flowToolbar.Controls.Add(this.lblBranch);
            this.flowToolbar.Controls.Add(this.pnlBranch);
            this.flowToolbar.Controls.Add(this.lblType);
            this.flowToolbar.Controls.Add(this.pnlType);
            this.flowToolbar.Controls.Add(this.lblCategory);
            this.flowToolbar.Controls.Add(this.pnlCategory);
            this.flowToolbar.Controls.Add(this.lblTrend);
            this.flowToolbar.Controls.Add(this.pnlTrend);
            this.flowToolbar.Controls.Add(this.btnRefresh);
            this.flowToolbar.Controls.Add(this.btnExport);
            this.flowToolbar.Controls.Add(this.btnPrint);
            this.flowToolbar.AutoSize = true;
            this.flowToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.flowToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowToolbar.Margin = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Padding = new System.Windows.Forms.Padding(0);
            this.flowToolbar.Name = "flowToolbar";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblFrom.Text = "FROM";
            this.lblFrom.UseMnemonic = false;
            this.lblFrom.Name = "lblFrom";
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "MMM d, yyyy";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.dtpFrom.Size = new System.Drawing.Size(140, 27);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.ValueChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblTo.Text = "TO";
            this.lblTo.UseMnemonic = false;
            this.lblTo.Name = "lblTo";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "MMM d, yyyy";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this.dtpTo.Size = new System.Drawing.Size(140, 27);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ValueChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblBranch.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblBranch.Text = "BRANCH";
            this.lblBranch.UseMnemonic = false;
            this.lblBranch.Name = "lblBranch";
            // 
            // pnlBranch
            // 
            this.pnlBranch.Controls.Add(this.cboBranch);
            this.pnlBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlBranch.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlBranch.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlBranch.Size = new System.Drawing.Size(180, 38);
            this.pnlBranch.Name = "pnlBranch";
            // 
            // cboBranch
            // 
            this.cboBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboBranch.ItemHeight = 24;
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblType.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblType.Text = "TYPE";
            this.lblType.UseMnemonic = false;
            this.lblType.Name = "lblType";
            // 
            // pnlType
            // 
            this.pnlType.Controls.Add(this.cboType);
            this.pnlType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlType.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlType.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlType.Size = new System.Drawing.Size(125, 38);
            this.pnlType.Name = "pnlType";
            // 
            // cboType
            // 
            this.cboType.Items.AddRange(new object[] { "All types", "Feedback", "Inquiry", "Complaint" });
            this.cboType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboType.ItemHeight = 24;
            this.cboType.Name = "cboType";
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblCategory.Text = "CATEGORY";
            this.lblCategory.UseMnemonic = false;
            this.lblCategory.Name = "lblCategory";
            // 
            // pnlCategory
            // 
            this.pnlCategory.Controls.Add(this.cboCategory);
            this.pnlCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlCategory.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlCategory.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlCategory.Size = new System.Drawing.Size(150, 38);
            this.pnlCategory.Name = "pnlCategory";
            // 
            // cboCategory
            // 
            this.cboCategory.Items.AddRange(new object[] { "All categories", "Service", "Product Quality", "Cleanliness", "Price", "Wait Time", "Ambiance", "Staff Behavior", "Other" });
            this.cboCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCategory.ItemHeight = 24;
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblTrend
            // 
            this.lblTrend.AutoSize = true;
            this.lblTrend.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblTrend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(89)))), ((int)(((byte)(74)))));
            this.lblTrend.Margin = new System.Windows.Forms.Padding(0, 12, 8, 0);
            this.lblTrend.Text = "TREND";
            this.lblTrend.UseMnemonic = false;
            this.lblTrend.Name = "lblTrend";
            // 
            // pnlTrend
            // 
            this.pnlTrend.Controls.Add(this.cboTrend);
            this.pnlTrend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            this.pnlTrend.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.pnlTrend.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.pnlTrend.Size = new System.Drawing.Size(110, 38);
            this.pnlTrend.Name = "pnlTrend";
            // 
            // cboTrend
            // 
            this.cboTrend.Items.AddRange(new object[] { "Weekly", "Monthly" });
            this.cboTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTrend.ItemHeight = 24;
            this.cboTrend.Name = "cboTrend";
            this.cboTrend.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRefresh.Size = new System.Drawing.Size(100, 38);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnExport.Size = new System.Drawing.Size(140, 38);
            this.btnExport.Text = "Export to CSV";
            this.btnExport.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnExport.Name = "btnExport";
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnPrint.Size = new System.Drawing.Size(96, 38);
            this.btnPrint.Text = "Print";
            this.btnPrint.Variant = BrewHaven.WinForms.Controls.ButtonVariant.Secondary;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Click += new System.EventHandler(this.BtnPrint_Click);
            // 
            // ConcernMonitorForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlScroller);
            this.Controls.Add(this.pnlToolbar);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Text = "Customer Feedback Monitoring";
            this.Name = "ConcernMonitorForm";
            this.Load += new System.EventHandler(this.ConcernMonitorForm_Load);
            this.pnlTrend.ResumeLayout(false);
            this.pnlTrend.PerformLayout();
            this.pnlCategory.ResumeLayout(false);
            this.pnlCategory.PerformLayout();
            this.pnlType.ResumeLayout(false);
            this.pnlType.PerformLayout();
            this.pnlBranch.ResumeLayout(false);
            this.pnlBranch.PerformLayout();
            this.flowToolbar.ResumeLayout(false);
            this.flowToolbar.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlConcernsHeader.ResumeLayout(false);
            this.pnlConcernsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConcerns)).EndInit();
            this.pnlConcernsCard.ResumeLayout(false);
            this.pnlConcernsCard.PerformLayout();
            this.pnlTrendHeader.ResumeLayout(false);
            this.pnlTrendHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrend)).EndInit();
            this.pnlTrendCard.ResumeLayout(false);
            this.pnlTrendCard.PerformLayout();
            this.pnlAttentionHeader.ResumeLayout(false);
            this.pnlAttentionHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNeedsAttention)).EndInit();
            this.pnlAttentionCard.ResumeLayout(false);
            this.pnlAttentionCard.PerformLayout();
            this.pnlRatingBranchHeader.ResumeLayout(false);
            this.pnlRatingBranchHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatingBranch)).EndInit();
            this.pnlRatingBranchCard.ResumeLayout(false);
            this.pnlRatingBranchCard.PerformLayout();
            this.pnlRatingCatHeader.ResumeLayout(false);
            this.pnlRatingCatHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRatingCategory)).EndInit();
            this.pnlRatingCatCard.ResumeLayout(false);
            this.pnlRatingCatCard.PerformLayout();
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlTopHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopComplaints)).EndInit();
            this.pnlTopCard.ResumeLayout(false);
            this.pnlTopCard.PerformLayout();
            this.pnlCategoryHeader.ResumeLayout(false);
            this.pnlCategoryHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategory)).EndInit();
            this.pnlCategoryCard.ResumeLayout(false);
            this.pnlCategoryCard.PerformLayout();
            this.flowDaysCard.ResumeLayout(false);
            this.flowDaysCard.PerformLayout();
            this.pnlDaysCard.ResumeLayout(false);
            this.pnlDaysCard.PerformLayout();
            this.flowRateCard.ResumeLayout(false);
            this.flowRateCard.PerformLayout();
            this.pnlRateCard.ResumeLayout(false);
            this.pnlRateCard.PerformLayout();
            this.flowRatingCard.ResumeLayout(false);
            this.flowRatingCard.PerformLayout();
            this.pnlRatingCard.ResumeLayout(false);
            this.pnlRatingCard.PerformLayout();
            this.flowDoneCard.ResumeLayout(false);
            this.flowDoneCard.PerformLayout();
            this.pnlDoneCard.ResumeLayout(false);
            this.pnlDoneCard.PerformLayout();
            this.flowInProgressCard.ResumeLayout(false);
            this.flowInProgressCard.PerformLayout();
            this.pnlInProgressCard.ResumeLayout(false);
            this.pnlInProgressCard.PerformLayout();
            this.flowOpenCard.ResumeLayout(false);
            this.flowOpenCard.PerformLayout();
            this.pnlOpenCard.ResumeLayout(false);
            this.pnlOpenCard.PerformLayout();
            this.flowTotalCard.ResumeLayout(false);
            this.flowTotalCard.PerformLayout();
            this.pnlTotalCard.ResumeLayout(false);
            this.pnlTotalCard.PerformLayout();
            this.flowCards.ResumeLayout(false);
            this.flowCards.PerformLayout();
            this.tlpContent.ResumeLayout(false);
            this.tlpContent.PerformLayout();
            this.pnlScroller.ResumeLayout(false);
            this.pnlScroller.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlScroller;
        private System.Windows.Forms.TableLayoutPanel tlpContent;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.FlowLayoutPanel flowCards;
        private BrewHaven.WinForms.Controls.CardPanel pnlTotalCard;
        private System.Windows.Forms.FlowLayoutPanel flowTotalCard;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private BrewHaven.WinForms.Controls.CardPanel pnlOpenCard;
        private System.Windows.Forms.FlowLayoutPanel flowOpenCard;
        private System.Windows.Forms.Label lblOpenCaption;
        private System.Windows.Forms.Label lblOpen;
        private BrewHaven.WinForms.Controls.CardPanel pnlInProgressCard;
        private System.Windows.Forms.FlowLayoutPanel flowInProgressCard;
        private System.Windows.Forms.Label lblInProgressCaption;
        private System.Windows.Forms.Label lblInProgress;
        private BrewHaven.WinForms.Controls.CardPanel pnlDoneCard;
        private System.Windows.Forms.FlowLayoutPanel flowDoneCard;
        private System.Windows.Forms.Label lblDoneCaption;
        private System.Windows.Forms.Label lblDone;
        private BrewHaven.WinForms.Controls.CardPanel pnlRatingCard;
        private System.Windows.Forms.FlowLayoutPanel flowRatingCard;
        private System.Windows.Forms.Label lblRatingCaption;
        private System.Windows.Forms.Label lblAvgRating;
        private BrewHaven.WinForms.Controls.CardPanel pnlRateCard;
        private System.Windows.Forms.FlowLayoutPanel flowRateCard;
        private System.Windows.Forms.Label lblRateCaption;
        private System.Windows.Forms.Label lblResolutionRate;
        private BrewHaven.WinForms.Controls.CardPanel pnlDaysCard;
        private System.Windows.Forms.FlowLayoutPanel flowDaysCard;
        private System.Windows.Forms.Label lblDaysCaption;
        private System.Windows.Forms.Label lblAvgDays;
        private BrewHaven.WinForms.Controls.CardPanel pnlCategoryCard;
        private System.Windows.Forms.DataGridView dgvCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBar;
        private System.Windows.Forms.Panel pnlCategoryHeader;
        private System.Windows.Forms.Label lblCategorySub;
        private System.Windows.Forms.Label lblCategoryTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlTopCard;
        private System.Windows.Forms.DataGridView dgvTopComplaints;
        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblTopSub;
        private System.Windows.Forms.Label lblTopTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlRatingCatCard;
        private System.Windows.Forms.DataGridView dgvRatingCategory;
        private System.Windows.Forms.Panel pnlRatingCatHeader;
        private System.Windows.Forms.Label lblRatingCatSub;
        private System.Windows.Forms.Label lblRatingCatTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlRatingBranchCard;
        private System.Windows.Forms.DataGridView dgvRatingBranch;
        private System.Windows.Forms.Panel pnlRatingBranchHeader;
        private System.Windows.Forms.Label lblRatingBranchSub;
        private System.Windows.Forms.Label lblRatingBranchTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlAttentionCard;
        private System.Windows.Forms.DataGridView dgvNeedsAttention;
        private System.Windows.Forms.DataGridViewButtonColumn colAttentionView;
        private System.Windows.Forms.Panel pnlAttentionHeader;
        private System.Windows.Forms.Label lblAttentionSub;
        private System.Windows.Forms.Label lblAttentionTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlTrendCard;
        private System.Windows.Forms.DataGridView dgvTrend;
        private System.Windows.Forms.Panel pnlTrendHeader;
        private System.Windows.Forms.Label lblTrendSub;
        private System.Windows.Forms.Label lblTrendTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlConcernsCard;
        private System.Windows.Forms.DataGridView dgvConcerns;
        private System.Windows.Forms.DataGridViewButtonColumn colConcernsView;
        private System.Windows.Forms.Panel pnlConcernsHeader;
        private System.Windows.Forms.Label lblConcernsSub;
        private System.Windows.Forms.Label lblConcernsTitle;
        private BrewHaven.WinForms.Controls.CardPanel pnlToolbar;
        private System.Windows.Forms.FlowLayoutPanel flowToolbar;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblBranch;
        private BrewHaven.WinForms.Controls.InputPanel pnlBranch;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboBranch;
        private System.Windows.Forms.Label lblType;
        private BrewHaven.WinForms.Controls.InputPanel pnlType;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboType;
        private System.Windows.Forms.Label lblCategory;
        private BrewHaven.WinForms.Controls.InputPanel pnlCategory;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboCategory;
        private System.Windows.Forms.Label lblTrend;
        private BrewHaven.WinForms.Controls.InputPanel pnlTrend;
        private BrewHaven.WinForms.Controls.ThemedComboBox cboTrend;
        private BrewHaven.WinForms.Controls.RoundedButton btnRefresh;
        private BrewHaven.WinForms.Controls.RoundedButton btnExport;
        private BrewHaven.WinForms.Controls.RoundedButton btnPrint;
    }
}
