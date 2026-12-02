using System.Drawing;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>One horizontal bar: label, value and extra tooltip lines.</summary>
public sealed record HorizontalBar(string Label, decimal Value, string[]? Details = null);

/// <summary>
/// Horizontal bar chart (e.g. Top-Selling Menu Items): labels on the left, bars with their value at the end,
/// an x axis along the bottom and hover tooltips. One series, so the legend shows its name.
/// </summary>
public sealed class HorizontalBarChartControl : ChartBase
{
    private List<HorizontalBar> bars = [];
    private string seriesName = "";
    private Color barColor = Ui.CoffeeBrown;
    private Rectangle plot;
    private float rowHeight;

    public HorizontalBarChartControl()
    {
        ValueFormat = Fmt.Count;
        AxisFormat = Fmt.Compact;
    }

    public void SetData(IEnumerable<HorizontalBar> data, string name, Color color)
    {
        bars = data.ToList(); seriesName = name; barColor = color;
        Invalidate();
    }

    protected override bool HasData => bars.Any(b => b.Value > 0);
    protected override IEnumerable<(string Name, Color Color)> LegendItems => string.IsNullOrEmpty(seriesName) ? [] : [(seriesName, barColor)];

    protected override void PaintChart(Graphics g, Rectangle area)
    {
        int labelWidth = Math.Min(area.Width * 2 / 5,
            bars.Max(b => TextRenderer.MeasureText(g, b.Label, Ui.Small, Size.Empty, TextFormatFlags.NoPadding).Width) + 12);
        var (axisMax, step) = Scale(bars.Max(b => b.Value));
        int valueRoom = TextRenderer.MeasureText(g, ValueFormat(axisMax), Ui.SmallBold, Size.Empty, TextFormatFlags.NoPadding).Width + 10;
        plot = new Rectangle(area.Left + labelWidth, area.Top + 4, Math.Max(20, area.Width - labelWidth - valueRoom), Math.Max(20, area.Height - 4 - 24));
        rowHeight = plot.Height / (float)bars.Count;
        int ticks = (int)Math.Round(axisMax / step);

        using (var grid = new Pen(Ui.Cream) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
        {
            for (int i = 0; i <= ticks; i++)
            {
                float x = plot.Left + plot.Width * i / (float)ticks;
                if (i > 0) g.DrawLine(grid, x, plot.Top, x, plot.Bottom);
                TextRenderer.DrawText(g, AxisFormat(step * i), Ui.Small, new Rectangle((int)x - 30, plot.Bottom + 5, 60, 18), Ui.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
            }
        }
        using (var axis = new Pen(Ui.Border)) g.DrawLine(axis, plot.Left, plot.Top, plot.Left, plot.Bottom);

        float barHeight = Math.Min(rowHeight * 0.62f, 22f);
        for (int i = 0; i < bars.Count; i++)
        {
            float y = plot.Top + rowHeight * i;
            if (i == HoverIndex)
            {
                using var band = new SolidBrush(Color.FromArgb(120, Ui.Ivory));
                g.FillRectangle(band, area.Left, y, area.Width, rowHeight);
            }
            TextRenderer.DrawText(g, bars[i].Label, i == HoverIndex ? Ui.SmallBold : Ui.Small, new Rectangle(area.Left, (int)y, labelWidth - 10, (int)rowHeight),
                Ui.Espresso, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            float w = axisMax == 0 ? 0 : (float)(bars[i].Value / axisMax) * plot.Width;
            if (w > 0)
            {
                var bar = new RectangleF(plot.Left, y + (rowHeight - barHeight) / 2, Math.Max(w, 2), barHeight);
                using var path = Ui.RoundRect(bar, Math.Min(5f, barHeight / 2));
                using var b = new SolidBrush(i == 0 ? Ui.DarkChocolate : barColor);
                g.FillPath(b, path);
            }
            TextRenderer.DrawText(g, ValueFormat(bars[i].Value), Ui.SmallBold, new Point((int)(plot.Left + w + 6), (int)(y + rowHeight / 2 - 8)), Ui.Espresso,
                TextFormatFlags.NoPadding);
        }
    }

    protected override int HitTest(Point p)
    {
        if (bars.Count == 0 || rowHeight <= 0 || p.Y < plot.Top || p.Y >= plot.Bottom || p.X > plot.Right + 60) return -1;
        int index = (int)((p.Y - plot.Top) / rowHeight);
        return index >= 0 && index < bars.Count ? index : -1;
    }

    protected override IReadOnlyList<string> TooltipLines(int index)
    {
        var lines = new List<string> { bars[index].Label, $"{seriesName}: {ValueFormat(bars[index].Value)}" };
        if (bars[index].Details is string[] extra) lines.AddRange(extra);
        return lines;
    }
}
