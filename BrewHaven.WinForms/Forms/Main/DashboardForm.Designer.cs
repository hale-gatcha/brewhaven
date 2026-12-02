#nullable disable
namespace BrewHaven.WinForms.Forms.Main
{
    partial class DashboardForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.topBar = new BrewHaven.WinForms.Controls.Dashboard.TopBar();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMenu = new System.Windows.Forms.Label();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlUserCard = new System.Windows.Forms.Panel();
            this.pnlLogoutGap = new System.Windows.Forms.Panel();
            this.btnLogout = new BrewHaven.WinForms.Controls.Dashboard.SidebarButton();
            this.tmrBell = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBody
            //
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Padding = new System.Windows.Forms.Padding(28, 20, 28, 28);
            this.pnlBody.Name = "pnlBody";
            //
            // topBar
            //
            this.topBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(34)))), ((int)(((byte)(10)))));
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Size = new System.Drawing.Size(1024, 84);
            this.topBar.PageTitle = "";
            this.topBar.PageSubtitle = "";
            this.topBar.RoleName = "";
            this.topBar.DateText = "";
            this.topBar.Name = "topBar";
            this.topBar.ChangePasswordClicked += new System.EventHandler(this.TopBar_ChangePasswordClicked);
            this.topBar.LogoutClicked += new System.EventHandler(this.BtnLogout_Click);
            //
            // pnlSidebar
            //
            this.pnlSidebar.Controls.Add(this.flowNav);
            this.pnlSidebar.Controls.Add(this.lblMenu);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Controls.Add(this.pnlDivider);
            this.pnlSidebar.Controls.Add(this.pnlUserCard);
            this.pnlSidebar.Controls.Add(this.pnlLogoutGap);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(16, 0, 16, 16);
            this.pnlSidebar.Size = new System.Drawing.Size(256, 760);
            this.pnlSidebar.Name = "pnlSidebar";
            //
            // flowNav
            //
            this.flowNav.AutoScroll = true;
            this.flowNav.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.flowNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNav.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowNav.WrapContents = false;
            this.flowNav.Name = "flowNav";
            this.flowNav.Resize += new System.EventHandler(this.FlowNav_Resize);
            //
            // lblMenu
            //
            this.lblMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.lblMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F);
            this.lblMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(188)))), ((int)(((byte)(171)))));
            this.lblMenu.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblMenu.Size = new System.Drawing.Size(224, 26);
            this.lblMenu.Text = "MENU";
            this.lblMenu.Name = "lblMenu";
            //
            // pnlBrand
            //
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrand.Size = new System.Drawing.Size(224, 84);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBrand_Paint);
            //
            // pnlDivider
            //
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(34)))), ((int)(((byte)(10)))));
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDivider.Size = new System.Drawing.Size(224, 1);
            this.pnlDivider.Name = "pnlDivider";
            //
            // pnlUserCard
            //
            this.pnlUserCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.pnlUserCard.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUserCard.Size = new System.Drawing.Size(224, 64);
            this.pnlUserCard.Name = "pnlUserCard";
            this.pnlUserCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlUserCard_Paint);
            //
            // pnlLogoutGap
            //
            this.pnlLogoutGap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(28)))), ((int)(((byte)(8)))));
            this.pnlLogoutGap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLogoutGap.Size = new System.Drawing.Size(224, 8);
            this.pnlLogoutGap.Name = "pnlLogoutGap";
            //
            // btnLogout
            //
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.Glyph = "\uE7E8";
            this.btnLogout.Size = new System.Drawing.Size(224, 42);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            //
            // tmrBell
            //
            this.tmrBell.Interval = 60000;
            this.tmrBell.Tick += new System.EventHandler(this.TmrBell_Tick);
            //
            // DashboardForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.pnlSidebar);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(218)))), ((int)(((byte)(208)))));
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Text = "Brew Haven";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "DashboardForm";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private BrewHaven.WinForms.Controls.Dashboard.TopBar topBar;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.FlowLayoutPanel flowNav;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlUserCard;
        private System.Windows.Forms.Panel pnlLogoutGap;
        private BrewHaven.WinForms.Controls.Dashboard.SidebarButton btnLogout;
        private System.Windows.Forms.Timer tmrBell;
    }
}
