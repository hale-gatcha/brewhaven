using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>One donut slice: legend name, colour and value.</summary>
public sealed record DonutSlice(string Name, Color Color, decimal Value);

/// <summary>
/// Donut chart with a big centre figure (e.g. "78%" / "Positive") and a legend on the right listing each slice's count
/// and share. Hovering a slice thickens it and shows a tooltip.
/// </summary>
public sealed class DonutChartControl : ChartBase
{
    private List<DonutSlice> slices = [];
    private RectangleF ring;
    private float ringThickness;
    private string centerText = "";
    private string centerCaption = "";

    private static readonly Font CenterFont = FontHelper.SemiBold(20f);

    public DonutChartControl() => ValueFormat = Fmt.Count;

    [Category("Appearance"), DefaultValue("")]
    public string CenterText { get => centerText; set { centerText = value ?? ""; Invalidate(); } }

    [Category("Appearance"), DefaultValue("")]
    public string CenterCaption { get => centerCaption; set { centerCaption = value ?? ""; Invalidate(); } }

    public void SetData(IEnumerable<DonutSlice> data, string center, string caption)
    {
        slices = data.ToList(); centerText = center; centerCaption = caption;
        Invalidate();
    }

    private decimal Total => slices.Sum(s => Math.Max(0, s.Value));
    protected override bool HasData => Total > 0;
    protected override IEnumerable<(string Name, Color Color)> LegendItems => slices.Select(s => (s.Name, s.Color));
    protected override int LegendHeight => 0;   // legend is drawn beside the ring

    private string Percent(decimal value) => Total == 0 ? "0%" : $"{Math.Round(value * 100 / Total, 0):0}%";

    protected override void PaintChart(Graphics g, Rectangle area)
    {
        float diameter = Math.Min(area.Height - 16, area.Width * 0.5f);
        if (diameter < 40) return;
        float thickness = ringThickness = diameter * 0.17f;
        ring = new RectangleF(area.Left + 12 + thickness / 2, area.Top + (area.Height - diameter) / 2 + thickness / 2, diameter - thickness, diameter - thickness);

        float start = -90f;
        decimal total = Total;
        for (int i = 0; i < slices.Count; i++)
        {
            float sweep = (float)(Math.Max(0, slices[i].Value) / total) * 360f;
            if (sweep <= 0) continue;
            using var pen = new Pen(slices[i].Color, i == HoverIndex ? thickness + 6 : thickness) { StartCap = LineCap.Flat, EndCap = LineCap.Flat };
            g.DrawArc(pen, ring, start, Math.Min(sweep, 359.9f));
            start += sweep;
        }
        // Thin separators between slices.
        if (slices.Count(s => s.Value > 0) > 1)
        {
            start = -90f;
            using var sep = new Pen(Ui.EffectiveBack(this), 2f);
            foreach (DonutSlice s in slices)
            {
                float sweep = (float)(Math.Max(0, s.Value) / total) * 360f;
                if (sweep <= 0) continue;
                double rad = start * Math.PI / 180;
                float cx = ring.X + ring.Width / 2, cy = ring.Y + ring.Height / 2;
                float r1 = ring.Width / 2 - thickness / 2 - 4, r2 = ring.Width / 2 + thickness / 2 + 4;
                g.DrawLine(sep, cx + (float)Math.Cos(rad) * r1, cy + (float)Math.Sin(rad) * r1, cx + (float)Math.Cos(rad) * r2, cy + (float)Math.Sin(rad) * r2);
                start += sweep;
            }
        }

        // Centre figure
        var inner = Rectangle.Round(new RectangleF(ring.X + thickness / 2, ring.Y + thickness / 2, ring.Width - thickness, ring.Height - thickness));
        var top = new Rectangle(inner.X, inner.Y + inner.Height / 2 - 26, inner.Width, 34);
        var bottom = new Rectangle(inner.X, inner.Y + inner.Height / 2 + 6, inner.Width, 20);
        TextRenderer.DrawText(g, centerText, CenterFont, top, Ui.Espresso, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, centerCaption, Ui.Small, bottom, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);

        // Legend on the right: dot, name, count and share.
        int lx = (int)(ring.Right + thickness / 2 + 28), lw = area.Right - lx - 8;
        if (lw < 60) return;
        int rowH = 44, ly = area.Top + (area.Height - rowH * slices.Count) / 2;
        for (int i = 0; i < slices.Count; i++)
        {
            int y = ly + i * rowH;
            using (var b = new SolidBrush(slices[i].Color)) g.FillEllipse(b, lx, y + 5, 12, 12);
            TextRenderer.DrawText(g, slices[i].Name, i == HoverIndex ? Ui.BodyBold : Ui.Body, new Rectangle(lx + 20, y, lw - 20, 22), Ui.Espresso,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, $"{ValueFormat(slices[i].Value)}  ·  {Percent(slices[i].Value)}", Ui.Small, new Rectangle(lx + 20, y + 20, lw - 20, 18), Ui.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }

    protected override int HitTest(Point p)
    {
        if (ring.Width <= 0) return -1;
        float cx = ring.X + ring.Width / 2, cy = ring.Y + ring.Height / 2;
        double dx = p.X - cx, dy = p.Y - cy, dist = Math.Sqrt(dx * dx + dy * dy);
        float thickness = ringThickness;
        if (dist < ring.Width / 2 - thickness / 2 - 4 || dist > ring.Width / 2 + thickness / 2 + 6) return -1;
        double angle = Math.Atan2(dy, dx) * 180 / Math.PI + 90;
        if (angle < 0) angle += 360;
        double acc = 0; decimal total = Total;
        for (int i = 0; i < slices.Count; i++)
        {
            acc += (double)(Math.Max(0, slices[i].Value) / total) * 360;
            if (angle <= acc) return i;
        }
        return -1;
    }

    protected override IReadOnlyList<string> TooltipLines(int index) =>
        [slices[index].Name, $"{ValueFormat(slices[index].Value)} ({Percent(slices[index].Value)})"];
}
