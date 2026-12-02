using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Line chart (e.g. Mon-Sun, This Week vs Last Week) with legend, axis labels and a hover guide + tooltip.
/// The first series gets filled markers and a soft area fill; the others get hollow markers. Null values break the line.
/// </summary>
public sealed class LineChartControl : ChartBase
{
    private string[] categories = [];
    private List<ChartSeries> series = [];
    private Rectangle plot;

    public void SetData(IEnumerable<string> categoryNames, IEnumerable<ChartSeries> chartSeries)
    {
        categories = categoryNames.ToArray();
        series = chartSeries.ToList();
        Invalidate();
    }

    protected override bool HasData => categories.Length > 0 && series.Count > 0 && series.Any(s => s.Values.Any(v => v.HasValue));
    protected override IEnumerable<(string Name, Color Color)> LegendItems => series.Select(s => (s.Name, s.Color));

    private PointF PointAt(int index, decimal value, decimal axisMax)
    {
        float slot = plot.Width / (float)categories.Length;
        return new PointF(plot.Left + slot * index + slot / 2, plot.Bottom - (float)(value / axisMax) * plot.Height);
    }

    protected override void PaintChart(Graphics g, Rectangle area)
    {
        decimal max = series.SelectMany(s => s.Values).Max(v => v ?? 0);
        var (axisMax, step) = Scale(max);
        plot = DrawAxes(g, area, axisMax, step, categories);
        if (plot.Width < 20 || plot.Height < 20) return;

        if (HoverIndex >= 0)
        {
            float slot = plot.Width / (float)categories.Length;
            float gx = plot.Left + slot * HoverIndex + slot / 2;
            using var guide = new Pen(Ui.SandBeige) { DashStyle = DashStyle.Dash };
            g.DrawLine(guide, gx, plot.Top, gx, plot.Bottom);
        }

        // Draw the later series first so the main series sits on top.
        for (int s = series.Count - 1; s >= 0; s--)
        {
            ChartSeries line = series[s];
            bool primary = s == 0;
            foreach (List<PointF> run in Runs(line, axisMax))
            {
                if (primary && run.Count > 1)
                {
                    using var area2 = new GraphicsPath();
                    area2.AddLines(run.ToArray());
                    area2.AddLine(run[^1], new PointF(run[^1].X, plot.Bottom));
                    area2.AddLine(new PointF(run[^1].X, plot.Bottom), new PointF(run[0].X, plot.Bottom));
                    area2.CloseFigure();
                    using var fill = new LinearGradientBrush(new RectangleF(plot.Left, plot.Top - 1, plot.Width, plot.Height + 2),
                        Color.FromArgb(60, line.Color), Color.FromArgb(0, line.Color), LinearGradientMode.Vertical);
                    g.FillPath(fill, area2);
                }
                if (run.Count > 1)
                {
                    using var pen = new Pen(line.Color, primary ? 2.6f : 2f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
                    if (!primary) pen.DashStyle = DashStyle.Solid;
                    g.DrawLines(pen, run.ToArray());
                }
            }
            for (int i = 0; i < categories.Length && i < line.Values.Length; i++)
            {
                if (line.Values[i] is not decimal v) continue;
                PointF p = PointAt(i, v, axisMax);
                float r = i == HoverIndex ? 5.5f : 4f;
                var dot = new RectangleF(p.X - r, p.Y - r, r * 2, r * 2);
                using var b = new SolidBrush(primary ? line.Color : Color.White);
                g.FillEllipse(b, dot);
                using var pen = new Pen(line.Color, 2f);
                g.DrawEllipse(pen, dot);
            }
        }
    }

    /// <summary>Consecutive non-null points of a series, as screen points.</summary>
    private IEnumerable<List<PointF>> Runs(ChartSeries line, decimal axisMax)
    {
        var run = new List<PointF>();
        for (int i = 0; i < categories.Length; i++)
        {
            if (i < line.Values.Length && line.Values[i] is decimal v) run.Add(PointAt(i, v, axisMax));
            else if (run.Count > 0) { yield return run; run = []; }
        }
        if (run.Count > 0) yield return run;
    }

    protected override int HitTest(Point p)
    {
        if (categories.Length == 0 || p.X < plot.Left || p.X > plot.Right || p.Y < plot.Top - 10 || p.Y > plot.Bottom + 24) return -1;
        int index = (int)((p.X - plot.Left) / (plot.Width / (float)categories.Length));
        return index >= 0 && index < categories.Length ? index : -1;
    }

    protected override IReadOnlyList<string> TooltipLines(int index)
    {
        var lines = new List<string> { categories[index] };
        foreach (ChartSeries s in series)
            lines.Add($"{s.Name}: {(index < s.Values.Length && s.Values[index] is decimal v ? ValueFormat(v) : "-")}");
        return lines;
    }
}
