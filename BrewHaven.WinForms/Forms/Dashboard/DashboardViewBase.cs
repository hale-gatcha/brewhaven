using System.ComponentModel;
using System.Diagnostics;

namespace BrewHaven.WinForms.Forms.Dashboard;

/// <summary>
/// Shared behaviour of the four role dashboards:
/// every widget loads in the background (the form never freezes), shows "Loading..." the first time and "Unable to load"
/// if its own query fails (the other widgets still load), and everything refreshes every 60 seconds or when the banner's
/// refresh button is clicked. Not abstract so the Visual Studio designer can open the derived views.
/// </summary>
public class DashboardViewBase : UserControl
{
    private readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 60_000 };
    private readonly HashSet<IDashboardWidget> loaded = [];
    private WelcomeBanner? banner;
    private bool refreshing;

    protected readonly DashboardService Service = new();

    /// <summary>A refresh finished (the shell refreshes the bell at the same time).</summary>
    public event EventHandler? Refreshed;

    public DashboardViewBase()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        DoubleBuffered = true;
        BackColor = Ui.Background;
        refreshTimer.Tick += async (_, _) => await RefreshAsync();
    }

    protected static bool IsDesignTime => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    /// <summary>Weekday labels for the charts (index 0 = Monday).</summary>
    protected static readonly string[] WeekDays = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    /// <summary>Connects the banner's refresh button and "Updated ..." label to this view.</summary>
    protected void UseBanner(WelcomeBanner welcomeBanner)
    {
        banner = welcomeBanner;
        banner.RefreshClicked += async (_, _) => await RefreshAsync();
    }

    /// <summary>The window that owns pop-ups opened from this dashboard.</summary>
    protected IWin32Window DialogOwner => Ui.DialogOwner(this);

    /// <summary>
    /// Opens a page (with an optional filter chip) through <see cref="NavigationService"/>. When the role doesn't have that
    /// page, <paramref name="fallback"/> runs instead (usually a read-only drill-down), so no role ever reaches a page it can't use.
    /// </summary>
    protected static void Open(string pageKey, PageFilter? filter = null, Action? fallback = null)
    {
        if (!NavigationService.Navigate(pageKey, filter)) fallback?.Invoke();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || IsDesignTime) return;
        FontHelper.ApplyToAll(this);
        refreshTimer.Start();
        _ = RefreshAsync();
    }

    /// <summary>Reloads every widget in parallel. Ignored while a refresh is already running.</summary>
    public async Task RefreshAsync()
    {
        if (refreshing || IsDisposed) return;
        refreshing = true;
        if (banner is not null) banner.Refreshing = true;
        try
        {
            await Task.WhenAll(LoadWidgets().ToList());
        }
        finally
        {
            refreshing = false;
            if (!IsDisposed)
            {
                if (banner is not null) { banner.Refreshing = false; banner.LastUpdated = DateTime.Now; }
                Refreshed?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>One <see cref="LoadWidgetAsync"/> task per widget. Overridden by each dashboard.</summary>
    protected virtual IEnumerable<Task> LoadWidgets() => [];

    /// <summary>
    /// Runs <paramref name="query"/> on a worker thread, then <paramref name="apply"/> on the UI thread.
    /// A failure marks only this widget "Unable to load".
    /// </summary>
    protected async Task LoadWidgetAsync<T>(IDashboardWidget widget, Func<T> query, Action<T> apply)
    {
        if (!loaded.Contains(widget)) widget.State = WidgetState.Loading;   // auto-refresh keeps the old figures until new ones arrive
        try
        {
            T data = await Task.Run(query);
            if (IsDisposed) return;
            apply(data);
            widget.State = WidgetState.Ready;
            loaded.Add(widget);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Dashboard widget failed: {ex}");
            if (IsDisposed) return;
            widget.State = WidgetState.Error;
            loaded.Remove(widget);
        }
    }

    /// <summary>"Ana" from "Ana Santos" (the signed-in user's first name).</summary>
    protected static string FirstName =>
        (Session.CurrentUser?.FullName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";

    protected override void Dispose(bool disposing)
    {
        if (disposing) { refreshTimer.Stop(); refreshTimer.Dispose(); }
        base.Dispose(disposing);
    }
}
