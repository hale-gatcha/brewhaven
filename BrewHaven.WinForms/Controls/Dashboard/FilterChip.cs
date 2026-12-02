using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>Removable filter chip: "Filtered: Complaints ✕". Clicking it (or its ✕) raises <see cref="Removed"/>.</summary>
public sealed class FilterChip : Control
{
    private bool hover;

    public event EventHandler? Removed;

    public FilterChip(string text)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Text = text;
        Font = Ui.SmallBold;
        Cursor = Cursors.Hand;
        Height = 30;
        Margin = new Padding(0, 0, 8, 0);
        Width = TextRenderer.MeasureText("Filtered: " + text, Font, Size.Empty, TextFormatFlags.NoPadding).Width + 62;
        var tip = new ToolTip();
        tip.SetToolTip(this, "Clear this filter");
        Disposed += (_, _) => tip.Dispose();
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Removed?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.EffectiveBack(Parent));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var path = Ui.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Height / 2f))
        {
            using var b = new SolidBrush(hover ? Ui.CocoaBrown : Ui.CoffeeBrown); g.FillPath(b, path);
        }
        Icons.Draw(g, Icons.Filter, 8.5f, new Rectangle(10, 0, 16, Height), Ui.Cream);
        TextRenderer.DrawText(g, "Filtered: " + Text, Font, new Rectangle(30, 0, Width - 58, Height), Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        Icons.Draw(g, Icons.Close, 7.5f, new Rectangle(Width - 26, 0, 16, Height), Color.White);
    }
}

/// <summary>
/// A strip docked at the top of a page that holds the chip of a filter applied from a dashboard KPI.
/// <see cref="Show"/> adds (or replaces) it; removing the chip runs the page's "clear filter" action and hides the strip.
/// </summary>
public sealed class FilterChipBar : FlowLayoutPanel
{
    private FilterChipBar()
    {
        Dock = DockStyle.Top; Height = 42; Padding = new Padding(0, 0, 0, 10); Margin = Padding.Empty;
        BackColor = Ui.Background; WrapContents = false;
    }

    /// <summary>Shows "Filtered: <paramref name="text"/> ✕" at the top of <paramref name="page"/>.</summary>
    public static void Show(Control page, string text, Action onRemove)
    {
        Clear(page);
        var bar = new FilterChipBar();
        var chip = new FilterChip(text);
        chip.Removed += (_, _) =>
        {
            onRemove();
            page.BeginInvoke(() => Clear(page));
        };
        bar.BackColor = Ui.EffectiveBack(page);   // blends with a card (Ivory) or a page (Cream)
        bar.Controls.Add(chip);
        page.Controls.Add(bar);   // added last = docked outermost, so it sits above the page's toolbar
    }

    /// <summary>Removes the chip strip from <paramref name="page"/>, if any.</summary>
    public static void Clear(Control page)
    {
        foreach (FilterChipBar old in page.Controls.OfType<FilterChipBar>().ToList()) { page.Controls.Remove(old); old.Dispose(); }
    }
}
