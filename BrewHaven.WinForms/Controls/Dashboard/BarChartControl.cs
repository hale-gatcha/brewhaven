using System.ComponentModel;
using System.Drawing;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Vertical bar chart with legend, axis labels and hover tooltips. Several series are drawn side by side (grouped)
/// or on top of each other when <see cref="Stacked"/> is true (e.g. New vs Returning customers).
/// </summary>
public sealed class BarChartControl : ChartBase
{
    private string[] categories = [];
    private List<ChartSeries> series = [];
    private Rectangle plot;
    private bool stacked;

    /// <summary>Stack the series in one bar per category (the tooltip then also shows the total).</summary>
    [Category("Appearance"), DefaultValue(false)]
    public bool Stacked { get => stacked; set { stacked = value; Invalidate(); } }

    /// <summary>Replaces the chart data. Every series needs one value per category.</summary>
    public void SetData(IEnumerable<string> categoryNames, IEnumerable<ChartSeries> chartSeries)
    {
        categories = categoryNames.ToArray();
        series = chartSeries.ToList();
        Invalidate();
    }

    protected override bool HasData => categories.Length > 0 && series.Count > 0 && series.Any(s => s.Values.Any(v => v is > 0));
    protected override IEnumerable<(string Name, Color Color)> LegendItems => series.Select(s => (s.Name, s.Color));

    private decimal Value(int s, int c) => c < series[s].Values.Length ? series[s].Values[c] ?? 0 : 0;

    protected override void PaintChart(Graphics g, Rectangle area)
    {
        decimal max = stacked
            ? Enumerable.Range(0, categories.Length).Max(c => Enumerable.Range(0, series.Count).Sum(s => Math.Max(0, Value(s, c))))
            : series.SelectMany(s => s.Values).Max(v => v ?? 0);
        var (axisMax, step) = Scale(max);
        plot = DrawAxes(g, area, axisMax, step, categories);
        if (plot.Width < 20 || plot.Height < 20) return;

        float slot = plot.Width / (float)categories.Length;
        if (HoverIndex >= 0)
        {
            using var band = new SolidBrush(Color.FromArgb(120, Ui.Ivory));
            g.FillRectangle(band, plot.Left + slot * HoverIndex, plot.Top, slot, plot.Height);
        }

        if (stacked)
        {
            float barWidth = Math.Min(slot * 0.6f, 44f);
            for (int c = 0; c < categories.Length; c++)
            {
                float x = plot.Left + slot * c + (slot - barWidth) / 2, bottom = plot.Bottom;
                int topSeries = Enumerable.Range(0, series.Count).LastOrDefault(s => Value(s, c) > 0, -1);
                for (int s = 0; s < series.Count; s++)
                {
                    decimal v = Value(s, c);
                    if (v <= 0) continue;
                    float h = (float)(v / axisMax) * plot.Height;
                    var bar = new RectangleF(x, bottom - h, barWidth, h);
                    using (var path = s == topSeries ? TopRounded(bar, Math.Min(5f, barWidth / 2)) : Rect(bar))
                    using (var b = new SolidBrush(series[s].Color)) g.FillPath(b, path);
                    bottom -= h;
                }
            }
            return;
        }

        // One series (e.g. Sales by Branch): wide bars; several series: narrow bars side by side.
        float groupWidth = Math.Min(slot * 0.62f, series.Count == 1 ? 46f : 18f * series.Count + 6f * (series.Count - 1));
        float gap = series.Count > 1 ? Math.Min(6f, groupWidth * 0.12f) : 0;
        float width = (groupWidth - gap * (series.Count - 1)) / series.Count;
        for (int c = 0; c < categories.Length; c++)
        {
            float x = plot.Left + slot * c + (slot - groupWidth) / 2;
            for (int s = 0; s < series.Count; s++)
            {
                decimal v = Value(s, c);
                if (v > 0)
                {
                    float h = (float)(v / axisMax) * plot.Height;
                    var bar = new RectangleF(x, plot.Bottom - h, width, h);
                    using var path = TopRounded(bar, Math.Min(5f, width / 2));
                    using var b = new SolidBrush(series[s].Color);
                    g.FillPath(b, path);
                }
                x += width + gap;
            }
        }
    }

    private static System.Drawing.Drawing2D.GraphicsPath Rect(RectangleF r)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddRectangle(r);
        return path;
    }

    private static System.Drawing.Drawing2D.GraphicsPath TopRounded(RectangleF r, float radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d < 1) { path.AddRectangle(r); return path; }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddLine(r.Right, r.Y + d / 2, r.Right, r.Bottom);
        path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
        path.CloseFigure();
        return path;
    }

    protected override int HitTest(Point p)
    {
        if (!plot.Contains(p) || categories.Length == 0) return -1;
        int index = (int)((p.X - plot.Left) / (plot.Width / (float)categories.Length));
        return index >= 0 && index < categories.Length ? index : -1;
    }

    protected override IReadOnlyList<string> TooltipLines(int index)
    {
        var lines = new List<string> { categories[index] };
        foreach (ChartSeries s in series)
            lines.Add($"{s.Name}: {(index < s.Values.Length && s.Values[index] is decimal v ? ValueFormat(v) : "-")}");
        if (stacked && series.Count > 1)
            lines.Add($"Total: {ValueFormat(Enumerable.Range(0, series.Count).Sum(s => Value(s, index)))}");
        return lines;
    }
}
