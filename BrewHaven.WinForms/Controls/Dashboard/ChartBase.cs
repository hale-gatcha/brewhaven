using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>One chart series: name (legend), colour and one value per category (null = no point).</summary>
public sealed record ChartSeries(string Name, Color Color, decimal?[] Values);

/// <summary>
/// Shared plumbing for the GDI+ charts: double buffering, the legend, the hover tooltip (painted inside the control so
/// it never flickers), value formatting and the "No data yet" state.
/// </summary>
public abstract class ChartBase : Control
{
    private Point mouse = new(-1, -1);
    private int hoverIndex = -1;

    protected ChartBase()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        DoubleBuffered = true;
        Font = Ui.Small;
        ForeColor = Ui.Muted;
        BackColor = Color.White;
        Size = new Size(400, 240);
    }

    /// <summary>Formats values in tooltips (default ₱12,345.00).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<decimal, string> ValueFormat { get; set; } = Fmt.Peso2;

    /// <summary>Formats the y-axis labels (default ₱1.2k).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<decimal, string> AxisFormat { get; set; } = Fmt.PesoCompact;

    /// <summary>For counts (orders, customers, complaints): axis steps are whole numbers, so labels never read "0.5" or repeat.</summary>
    [Category("Behavior"), DefaultValue(false)]
    public bool IntegerAxis { get; set; }

    [Category("Appearance"), DefaultValue("No data yet")]
    public string EmptyText { get; set; } = "No data yet";

    /// <summary>A bar, point or slice was clicked (the index of the category / slice). Subscribe to make elements clickable.</summary>
    public event EventHandler<int>? ElementClicked;

    /// <summary>Index of the hovered element (category / slice), or -1.</summary>
    protected int HoverIndex => hoverIndex;

    protected abstract bool HasData { get; }

    /// <summary>Legend entries (name + colour), drawn top-right by default.</summary>
    protected abstract IEnumerable<(string Name, Color Color)> LegendItems { get; }

    /// <summary>Draws the chart into <paramref name="area"/> (the control minus the legend row).</summary>
    protected abstract void PaintChart(Graphics g, Rectangle area);

    /// <summary>Which element is under <paramref name="p"/> (-1 for none).</summary>
    protected abstract int HitTest(Point p);

    /// <summary>Tooltip lines for element <paramref name="index"/> (first line is bold).</summary>
    protected abstract IReadOnlyList<string> TooltipLines(int index);

    /// <summary>Height reserved at the top for the legend (0 when the chart draws its own).</summary>
    protected virtual int LegendHeight => 28;

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        mouse = e.Location;
        int index = HasData ? HitTest(e.Location) : -1;
        Cursor = index >= 0 && ElementClicked is not null ? Cursors.Hand : Cursors.Default;
        if (index != hoverIndex || index >= 0) { hoverIndex = index; Invalidate(); }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left || !HasData) return;
        int index = HitTest(e.Location);
        if (index >= 0) ElementClicked?.Invoke(this, index);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        mouse = new Point(-1, -1);
        if (hoverIndex != -1) { hoverIndex = -1; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e) => PaintCore(e.Graphics, showTooltip: true);

    /// <summary>
    /// The chart as an image (no tooltip). Used by "Export PNG": WinForms' DrawToBitmap skips these nested owner-drawn
    /// charts, so the export draws the panel and then this image on top of it.
    /// </summary>
    public Bitmap RenderToBitmap()
    {
        var bmp = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
        using var g = Graphics.FromImage(bmp);
        PaintCore(g, showTooltip: false);
        return bmp;
    }

    private void PaintCore(Graphics g, bool showTooltip)
    {
        g.Clear(Ui.EffectiveBack(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        if (Width < 40 || Height < 40) return;

        if (LegendHeight > 0) DrawLegend(g);
        var area = new Rectangle(0, LegendHeight, Width, Height - LegendHeight);
        if (!HasData)
        {
            TextRenderer.DrawText(g, EmptyText, Ui.Body, area, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        PaintChart(g, area);
        if (showTooltip && hoverIndex >= 0)
        {
            var lines = TooltipLines(hoverIndex).ToList();
            if (ElementClicked is not null) lines.Add("Click for details →");
            DrawTooltip(g, lines);
        }
    }

    /// <summary>Where <paramref name="c"/> sits inside <paramref name="root"/>, from the managed layout (Location of each parent).</summary>
    public static Point OffsetWithin(Control c, Control root)
    {
        var p = Point.Empty;
        for (Control? q = c; q is not null && q != root; q = q.Parent)
        {
            p.Offset(q.Location);
        }
        return p;
    }

    public static IEnumerable<ChartBase> ChartsIn(Control root) => Descendants(root).OfType<ChartBase>();

    internal static IEnumerable<Control> Descendants(Control c)
    {
        foreach (Control child in c.Controls)
        {
            yield return child;
            foreach (Control grand in Descendants(child)) yield return grand;
        }
    }

    internal static bool IsShownWithin(Control c, Control root)
    {
        for (Control? p = c; p is not null && p != root; p = p.Parent) if (!p.Visible) return false;
        return true;
    }

    private void DrawLegend(Graphics g)
    {
        int x = Width - 4;
        foreach (var (name, color) in LegendItems.Reverse())
        {
            Size size = TextRenderer.MeasureText(g, name, Ui.Small, Size.Empty, TextFormatFlags.NoPadding);
            x -= size.Width;
            TextRenderer.DrawText(g, name, Ui.Small, new Point(x, 4), Ui.Muted, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            x -= 16;
            using (var b = new SolidBrush(color)) g.FillEllipse(b, x, 7, 10, 10);
            x -= 18;
        }
    }

    private void DrawTooltip(Graphics g, IReadOnlyList<string> lines)
    {
        if (lines.Count == 0 || mouse.X < 0) return;
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        var sizes = lines.Select((l, i) => TextRenderer.MeasureText(g, l, i == 0 ? Ui.SmallBold : Ui.Small, Size.Empty, flags)).ToList();
        int w = sizes.Max(s => s.Width) + 24, lineH = 18, h = lines.Count * lineH + 14;
        int x = mouse.X + 14, y = mouse.Y - h - 8;
        if (x + w > Width - 2) x = mouse.X - w - 14;
        if (x < 2) x = 2;
        if (y < 2) y = mouse.Y + 18;
        if (y + h > Height - 2) y = Math.Max(2, Height - h - 2);

        var rect = new RectangleF(x, y, w, h);
        using (var shadow = Ui.RoundRect(new RectangleF(x + 1, y + 2, w, h), 8))
        using (var sb = new SolidBrush(Color.FromArgb(40, Ui.Espresso))) g.FillPath(sb, shadow);
        using (var path = Ui.RoundRect(rect, 8))
        using (var b = new SolidBrush(Ui.Espresso)) g.FillPath(b, path);
        for (int i = 0; i < lines.Count; i++)
            TextRenderer.DrawText(g, lines[i], i == 0 ? Ui.SmallBold : Ui.Small, new Point(x + 12, y + 7 + i * lineH),
                i == 0 ? Color.White : Ui.Cream, flags);
    }

    // ---- Helpers for the axis charts --------------------------------------------------------------

    /// <summary>A "nice" axis maximum and step (e.g. 0, 2.5k, 5k, 7.5k, 10k) for <paramref name="max"/>.</summary>
    /// <summary><see cref="NiceScale(decimal, int)"/> with whole-number steps when <see cref="IntegerAxis"/> is on.</summary>
    protected (decimal Max, decimal Step) Scale(decimal max)
    {
        var (axisMax, step) = NiceScale(max);
        if (!IntegerAxis || step >= 1 && step == Math.Floor(step)) return (axisMax, step);
        step = Math.Max(1, Math.Ceiling(step));
        int ticks = (int)Math.Max(1, Math.Ceiling(max / step));
        return (step * Math.Max(ticks, 1), step);
    }

    protected static (decimal Max, decimal Step) NiceScale(decimal max, int ticks = 4)
    {
        if (max <= 0) return (ticks, 1);
        double raw = (double)max / ticks;
        double magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        double residual = raw / magnitude;
        double nice = residual <= 1 ? 1 : residual <= 2 ? 2 : residual <= 2.5 ? 2.5 : residual <= 5 ? 5 : 10;
        decimal step = (decimal)(nice * magnitude);
        return (step * ticks, step);
    }

    /// <summary>Draws horizontal grid lines and y labels; returns the plot rectangle left of/above the axes.</summary>
    protected Rectangle DrawAxes(Graphics g, Rectangle area, decimal axisMax, decimal step, IReadOnlyList<string> categories)
    {
        int ticks = step <= 0 ? 4 : (int)Math.Round(axisMax / step);
        int labelWidth = 0;
        for (int i = 0; i <= ticks; i++)
            labelWidth = Math.Max(labelWidth, TextRenderer.MeasureText(g, AxisFormat(step * i), Ui.Small, Size.Empty, TextFormatFlags.NoPadding).Width);
        var plot = new Rectangle(area.Left + labelWidth + 10, area.Top + 8, area.Width - labelWidth - 14, area.Height - 8 - 26);
        if (plot.Width < 20 || plot.Height < 20) return plot;

        using var gridPen = new Pen(Ui.Cream) { DashStyle = DashStyle.Dash };
        for (int i = 0; i <= ticks; i++)
        {
            float y = plot.Bottom - plot.Height * i / (float)ticks;
            if (i > 0) g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            TextRenderer.DrawText(g, AxisFormat(step * i), Ui.Small, new Rectangle(area.Left, (int)y - 9, labelWidth + 4, 18), Ui.Muted,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        using (var axis = new Pen(Ui.Border)) g.DrawLine(axis, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

        float slot = plot.Width / (float)Math.Max(1, categories.Count);
        // Long series (e.g. 30 days): label every n-th category so labels never overlap; the hovered one is always shown.
        int widest = categories.Count == 0 ? 0 : categories.Max(c => TextRenderer.MeasureText(g, c, Ui.Small, Size.Empty, TextFormatFlags.NoPadding).Width);
        int every = Math.Max(1, (int)Math.Ceiling((widest + 8) / Math.Max(1f, slot)));
        for (int i = 0; i < categories.Count; i++)
        {
            if (i % every != 0 && i != HoverIndex) continue;
            int slotLabelWidth = Math.Max((int)slot, widest + 8);
            var r = new Rectangle((int)(plot.Left + slot * i + slot / 2 - slotLabelWidth / 2f), plot.Bottom + 6, slotLabelWidth, 18);
            TextRenderer.DrawText(g, categories[i], Ui.Small, r, i == HoverIndex ? Ui.Espresso : Ui.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
        }
        return plot;
    }
}
