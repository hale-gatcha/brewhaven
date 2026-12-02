namespace BrewHaven.WinForms.Services;

/// <summary>Raised after any archive or restore, so the main window can refresh the sidebar's Archive count badge.</summary>
public static class ArchiveNotifier
{
    public static event EventHandler? Changed;

    public static void Raise() => Changed?.Invoke(null, EventArgs.Empty);
}
