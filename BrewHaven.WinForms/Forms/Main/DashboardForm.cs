using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Forms.Main;

/// <summary>
/// Main window: sidebar with the signed-in role's pages (Dashboard first, active right after login), a top bar
/// (page title, date, notification bell, role dropdown) and the page body. Pages are forms hosted inside the body;
/// the dashboards are UserControls. The sidebar buttons depend on the role, so they are created at start-up.
/// </summary>
public partial class DashboardForm : Form
{
    /// <summary>A sidebar page: button text, module key, icon glyph, top-bar subtitle and what it opens.</summary>
    private sealed record Module(string Text, string Key, string Glyph, string Subtitle, Func<Control> Create);

    private const string DashboardKey = "Dashboard";

    private readonly List<SidebarButton> navButtons = [];
    private readonly NotificationService notifications = new();
    private readonly ArchiveService archiveService = new();
    private List<Module> modules = [];
    private bool bellLoading;
    private SidebarButton? archiveButton;
    private bool badgeLoading;

    /// <summary>True when the window closed because the user clicked Log out (not the window's X).</summary>
    public bool LoggedOut { get; private set; }

    private static string Role => Session.CurrentUser?.RoleName ?? "";

    public DashboardForm()
    {
        InitializeComponent();
        Text = $"Brew Haven - {DatabaseService.CurrentShopName} - {Session.CurrentUser?.FullName}";
        topBar.RoleName = Role;
        topBar.DateText = DateTime.Now.ToString("dddd, MMMM d");
        topBar.BellVisible = NotificationService.HasBell(Role);
    }

    /// <summary>The pages each role sees, in sidebar order. Dashboard is always first.</summary>
    private static List<Module> ModulesFor(string role) => role switch
    {
        // Super Admin: subscription plans and all user accounts.
        "Super Admin" =>
        [
            new("Dashboard", DashboardKey, Icons.Dashboard, "System overview across all branches", () => new SuperAdminDashboardView()),
            new("Subscription and T&C", "SA_Subscriptions", Icons.Subscription, "Create, edit and archive subscription plans and their terms & conditions", () => new SubscriptionListForm()),
            new("Manage Users", "SA_Users", Icons.Users, "Create, edit and archive user accounts, roles and branches", () => new UserListForm()),
        ],
        // Admin: the same pages (Users limited to Manager / Staff), plus Customer Feedback (manage, no Create), Branches and Reports.
        "Admin" =>
        [
            new("Dashboard", DashboardKey, Icons.Dashboard, "Customer concerns and feedback across all branches", () => new AdminDashboardView()),
            new("Subscription and T&C", "SA_Subscriptions", Icons.Subscription, "Create, edit and archive subscription plans and their terms & conditions", () => new SubscriptionListForm()),
            new("Manage Users", "SA_Users", Icons.Users, "Create, edit and archive Manager and Staff accounts", () => new UserListForm()),
            new("Customer Feedback", "AD_Feedback", Icons.Feedback, "Check and manage the concerns Staff logged: status and resolution", () => new FeedbackListForm()),
            new("Manage Branches", "AD_Branches", Icons.Branches, "Branch locations, contacts and branch managers", () => new BranchListForm()),
            new("Reports", "AD_Reports", Icons.Reports, "Sales, orders, feedback and branch summaries by date range", () => new ReportsForm()),
        ],
        // Manager: Customer Feedback is read-only monitoring for their branch; Reports is limited to their branch.
        "Manager" =>
        [
            new("Dashboard", DashboardKey, Icons.Dashboard, "Your branch this week", () => new ManagerDashboardView()),
            new("Customer Feedback", "MG_Feedback", Icons.Feedback, "Monitor concerns for your branch and see what to improve (read-only)", () => new ConcernMonitorForm()),
            new("View Customer History", "MG_History", Icons.History, "A customer's past orders and preferences (double-click an order for details)", () => new CustomerHistoryForm()),
            new("Redeem Rewards", "MG_Rewards", Icons.Rewards, "Redeem loyalty points for rewards and points promos", () => new RedeemRewardsForm()),
            new("Manage Promotions", "MG_Promotions", Icons.Promotions, "Create and update promos (set Inactive to stop a promo)", () => new PromotionListForm()),
            new("Retention Actions", PageKeys.RetentionActions, Icons.Retention, "Win back at-risk customers and record why each action was chosen", () => new RetentionActionsPage()),
            new("View Sales", "MG_Sales", Icons.Sales, "Paid sales by day, week or month, top sellers and promo usage", () => new SalesViewForm()),
            new("Inventory", "MG_Inventory", Icons.Inventory, "Stock levels and Stock In / Stock Out (see the Stock Status column)", () => new InventoryListForm()),
            new("Reports", "MG_Reports", Icons.Reports, "Sales, orders, feedback and branch summary for your branch", () => new ReportsForm(Session.CurrentUser?.BranchId ?? 0)),
        ],
        // Staff: walk-in customers, orders and logging customer concerns.
        "Staff" =>
        [
            new("Dashboard", DashboardKey, Icons.Dashboard, "Your branch today", () => new StaffDashboardView()),
            new("Customer Registration", "ST_Customers", Icons.AddCustomer, "Register walk-in customers (a customer code is generated automatically)", () => new CustomerListForm()),
            new("Browse Menu and Place Order", "ST_Order", Icons.Order, "Browse the menu, build the cart, then take payment right away", () => new PlaceOrderForm()),
            new("Record Customer Information", "ST_QuickCustomer", Icons.ContactInfo, "Quickly record a customer's name, contact number and email", () => new QuickCustomerForm()),
            new("Customer Concerns", "ST_Concerns", Icons.Concerns, "Log walk-in customers' feedback, inquiries and complaints", () => new StaffConcernsForm()),
        ],
        _ => [],
    };

    private void DashboardForm_Load(object sender, EventArgs e)
    {
        // Add any missing columns/tables the pages rely on (once per run; harmless if already done).
        try { DatabaseService.EnsureSchema(); }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not update the database for the latest pages. Some pages may show errors.\n{ex.Message}",
                "Database Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        modules = ModulesFor(Role);
        // Archive is the last sidebar item (just above Logout) for the roles that have it; Staff doesn't.
        if (ArchiveRules.HasArchivePage(Role))
            modules.Add(new("Archive", PageKeys.Archive, Icons.Archive, ArchiveSubtitle(Role), () => new ArchivePage()));
        foreach (Module module in modules)
        {
            var button = new SidebarButton(module.Text, module.Glyph) { Width = flowNav.ClientSize.Width - 2, PageKey = module.Key };
            button.Click += (_, _) => OpenModule(module);
            flowNav.Controls.Add(button);
            navButtons.Add(button);
            if (module.Key == PageKeys.Archive) archiveButton = button;
        }
        if (archiveButton is not null)
        {
            ArchiveNotifier.Changed += ArchiveNotifier_Changed;
            _ = RefreshArchiveBadgeAsync();
        }
        FontHelper.ApplyToAll(this);
        NavigationService.Register(Navigate, CanOpen);
        if (modules.Count > 0) OpenModule(modules[0]);   // every role lands on its Dashboard

        if (topBar.BellVisible)
        {
            _ = RefreshBellAsync();
            tmrBell.Start();
        }
    }

    /// <summary>Top-bar subtitle of the Archive page: what this role sees there.</summary>
    private static string ArchiveSubtitle(string role) => role switch
    {
        "Super Admin" => "Archived tenants, subscriptions, users and branches of every shop. Restore them here.",
        "Admin" => "Archived subscriptions, Manager / Staff accounts, branches and customer concerns. Restore them here.",
        _ => "Archived customers and your branch's inventory items. Restore them here.",
    };

    private void ArchiveNotifier_Changed(object? sender, EventArgs e) => _ = RefreshArchiveBadgeAsync();

    /// <summary>Recounts the archived records this role can see (off the UI thread) for the sidebar badge. Failures keep the old count.</summary>
    private async Task RefreshArchiveBadgeAsync()
    {
        if (badgeLoading || archiveButton is null) return;
        badgeLoading = true;
        try
        {
            int count = await Task.Run(archiveService.CountVisible);
            if (!IsDisposed && archiveButton is not null) archiveButton.BadgeCount = count;
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Archive badge refresh failed: {ex.Message}"); }
        finally { badgeLoading = false; }
    }

    private void OpenModule(Module module) => ShowPage(module.Text, module.Subtitle, module.Create(), module.Key);

    /// <summary>Puts <paramref name="page"/> in the body and highlights the sidebar item <paramref name="activeKey"/>.</summary>
    private void ShowPage(string title, string subtitle, Control page, string activeKey)
    {
        foreach (SidebarButton b in navButtons) b.Active = b.PageKey == activeKey;
        topBar.PageTitle = title;
        topBar.PageSubtitle = subtitle;

        pnlBody.SuspendLayout();
        foreach (Control c in pnlBody.Controls.Cast<Control>().ToList()) { pnlBody.Controls.Remove(c); c.Dispose(); }
        if (page is Form form)
        {
            form.TopLevel = false; form.FormBorderStyle = FormBorderStyle.None; form.BackColor = Ui.Background;
        }
        if (page is DashboardViewBase dashboard) dashboard.Refreshed += (_, _) => _ = RefreshBellAsync();
        page.Dock = DockStyle.Fill;
        pnlBody.Controls.Add(page);
        pnlBody.ResumeLayout(true);
        page.Show();
    }

    // ---- Navigation (KPI cards, "View All" links) ------------------------------------------------------

    /// <summary>True when the signed-in role has the page (Activity Log: Super Admin only).</summary>
    private bool CanOpen(string key) => key == PageKeys.ActivityLog ? Role == RoleGuard.SuperAdmin : Find(key) is not null;

    /// <summary>
    /// Opens a page with an optional filter (the page shows a removable chip). Returns false, and opens nothing, when the
    /// role doesn't have the page, so callers can show a read-only drill-down instead.
    /// </summary>
    private bool Navigate(string key, PageFilter? filter)
    {
        if (!CanOpen(key)) return false;
        if (key == PageKeys.ActivityLog)
        {
            // Not a sidebar item: Dashboard stays highlighted.
            ShowPage("Activity Log", "Every recorded system activity (read-only)", new ActivityLogForm(), DashboardKey);
            return true;
        }
        Module module = Find(key)!;
        Control page = module.Create();
        if (filter is not null && page is IFilterablePage filterable) filterable.ApplyFilter(filter);
        ShowPage(module.Text, module.Subtitle, page, module.Key);
        return true;
    }

    private Module? Find(string key) => modules.FirstOrDefault(m => m.Key == key);

    // ---- Bell ---------------------------------------------------------------------------------------

    private void TmrBell_Tick(object? sender, EventArgs e) => _ = RefreshBellAsync();

    /// <summary>Reloads the bell's list off the UI thread. A failure keeps the previous list.</summary>
    private async Task RefreshBellAsync()
    {
        if (bellLoading || !topBar.BellVisible) return;
        bellLoading = true;
        try
        {
            string role = Role;
            NotificationFeed? feed = await Task.Run(() => notifications.Load(role));
            if (!IsDisposed) topBar.Feed = feed;
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Bell refresh failed: {ex.Message}"); }
        finally { bellLoading = false; }
    }

    // ---- Top bar / sidebar actions ------------------------------------------------------------------

    private void TopBar_ChangePasswordClicked(object? sender, EventArgs e)
    {
        using var dialog = new ChangePasswordDialog();
        dialog.ShowDialog(this);
    }

    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        tmrBell.Stop();
        LoggedOut = true;
        AuthService.Logout();
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        tmrBell.Stop();
        ArchiveNotifier.Changed -= ArchiveNotifier_Changed;
        NavigationService.Register(null, null);
        base.OnFormClosed(e);
    }

    private void FlowNav_Resize(object? sender, EventArgs e)
    {
        foreach (Control c in flowNav.Controls) c.Width = flowNav.ClientSize.Width - 2;
    }

    private void PnlBrand_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        BrandPanel.DrawLogo(g, new Rectangle(4, 22, 42, 42));
        TextRenderer.DrawText(g, "Brew Haven", Ui.SubHeading, new Point(54, 22), Color.White);
        TextRenderer.DrawText(g, "Coffee Shop", Ui.Small, new Point(55, 44), Ui.OnDarkMuted);
    }

    private void PnlUserCard_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        string name = Session.CurrentUser?.FullName ?? "";
        string initials = string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(w => char.ToUpperInvariant(w[0])));
        using (var b = new SolidBrush(Ui.SidebarActive)) g.FillEllipse(b, 4, 14, 38, 38);
        TextRenderer.DrawText(g, initials, Ui.SmallBold, new Rectangle(4, 14, 38, 38), Ui.Accent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        var w = pnlUserCard.Width - 60;
        TextRenderer.DrawText(g, name, Ui.BodyBold, new Rectangle(52, 14, w, 20), Color.White, TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, Session.CurrentUser?.RoleName ?? "", Ui.Small, new Rectangle(52, 34, w, 18), Ui.OnDarkMuted, TextFormatFlags.EndEllipsis);
    }
}
