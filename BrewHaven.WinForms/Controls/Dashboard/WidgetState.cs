namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>What a dashboard widget is showing: the "Loading..." placeholder, its data, or "Unable to load".</summary>
public enum WidgetState { Loading, Ready, Error }

/// <summary>A dashboard widget whose data is loaded in the background (stat cards and section panels).</summary>
public interface IDashboardWidget
{
    WidgetState State { get; set; }
}
