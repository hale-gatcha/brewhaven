namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>TableLayoutPanel with double buffering turned on, so the dashboard grid doesn't flicker while resizing.</summary>
public sealed class BufferedTableLayoutPanel : TableLayoutPanel
{
    public BufferedTableLayoutPanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
}
