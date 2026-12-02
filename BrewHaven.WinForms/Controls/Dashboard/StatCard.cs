using System.ComponentModel;
using System.Drawing;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Dashboard KPI card: icon, label, big value and a trend line (arrow + "+12%" + "vs last month").
/// Clickable is built in: with <see cref="Clickable"/> on (the default) the card shows a hand cursor, a darker border and a
/// "View details →" hint on hover, and raises <see cref="Clicked"/>. Fully painted, so it never flickers.
/// </summary>
public sealed class StatCard : RoundedPanel, IDashboardWidget
{
    private const string HintText = "View details →";

    private string glyph = Icons.Dashboard;
    private bool glyphIsText;
    private string title = "Title";
    private string valueText = "0";
    private string? note;
    private TrendInfo? trend;
    private string trendCaption = "vs last month";
    private bool inverseTrend;
    private bool clickable = true;
    private bool hover;
    private WidgetState state = WidgetState.Loading;

    private static readonly float[] ValueSizes = [18f, 16f, 14f, 12f];

    /// <summary>The card was clicked (only while <see cref="Clickable"/> is true).</summary>
    public event EventHandler? Clicked;

    public StatCard()
    {
        FillColor = Color.White;
        Radius = 12;
        Size = new Size(220, 118);
        MinimumSize = new Size(150, 104);
        TabStop = false;
        Cursor = Cursors.Hand;
    }

    /// <summary>Segoe MDL2 glyph, or plain text (such as ₱) drawn in Poppins when <see cref="GlyphIsText"/> is true.</summary>
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Glyph { get => glyph; set { glyph = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DefaultValue(false)] public bool GlyphIsText { get => glyphIsText; set { glyphIsText = value; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Title { get => title; set { title = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string ValueText { get => valueText; set { valueText = value ?? ""; Invalidate(); } }

    /// <summary>Small extra figure on the right of the trend line (e.g. "3 open").</summary>
    [Category("Appearance"), DefaultValue(null)] public string? Note { get => note; set { note = value; Invalidate(); } }
    [Category("Appearance"), DefaultValue("vs last month")] public string TrendCaption { get => trendCaption; set { trendCaption = value ?? ""; Invalidate(); } }

    /// <summary>For figures where going up is bad (complaints, low stock, at-risk customers): up is red and down is green.</summary>
    [Category("Behavior"), DefaultValue(false)] public bool InverseTrend { get => inverseTrend; set { inverseTrend = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TrendInfo? Trend { get => trend; set { trend = value; Invalidate(); } }

    /// <summary>Hand cursor, hover border and "View details →" hint, and raises <see cref="Clicked"/>. On by default.</summary>
    [Category("Behavior"), DefaultValue(true)]
    public bool Clickable { get => clickable; set { clickable = value; Cursor = value ? Cursors.Hand : Cursors.Default; SetHover(hover); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WidgetState State { get => state; set { state = value; Invalidate(); } }

    /// <summary>Sets the value and its trend in one go and marks the card Ready.</summary>
    public void SetValue(string value, TrendInfo? trendInfo, string? noteText = null)
    {
        valueText = value; trend = trendInfo; note = noteText; state = WidgetState.Ready;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { SetHover(true); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { SetHover(false); base.OnMouseLeave(e); }

    private void SetHover(bool value)
    {
        hover = value;
        BorderColor = clickable && hover ? Ui.CocoaBrown : Ui.Border;   // BorderColor invalidates
    }

    protected override void OnClick(EventArgs e)
    {
        if (!clickable) return;
        base.OnClick(e);
        Clicked?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>The largest value font (18pt down to 12pt) that fits, so "5 Items" or "₱125,580" never get cut.</summary>
    private static Font FitValueFont(Graphics g, string text, int width)
    {
        foreach (float size in ValueSizes)
        {
            Font font = FontHelper.SemiBold(size);
            if (TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding).Width <= width) return font;
        }
        return FontHelper.SemiBold(ValueSizes[^1]);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        bool compact = Width < 210;                       // narrow cards (small windows): tighter layout
        int pad = compact ? 14 : 18, iconSize = compact ? 36 : 42;
        var circle = new Rectangle(pad, pad, iconSize, iconSize);
        Color iconBack = clickable && hover ? Ui.Cream : Ui.Ivory;
        if (glyphIsText)
        {
            using (var b = new SolidBrush(iconBack)) { g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; g.FillEllipse(b, circle); }
            TextRenderer.DrawText(g, glyph, FontHelper.SemiBold(compact ? 12f : 14f), circle, Ui.CoffeeBrown,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
        else Icons.DrawCircle(g, glyph, compact ? 12f : 14f, circle, iconBack, Ui.CoffeeBrown);

        int textLeft = circle.Right + (compact ? 10 : 14), textWidth = Math.Max(10, Width - textLeft - pad);
        const TextFormatFlags oneLine = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, title, compact ? Ui.Small : Ui.Body, new Rectangle(textLeft, pad, textWidth, 20), Ui.Muted, oneLine | TextFormatFlags.VerticalCenter);

        var valueRect = new Rectangle(textLeft, pad + 20, textWidth, 34);
        int y = Height - pad - 18;
        switch (state)
        {
            case WidgetState.Loading:
                TextRenderer.DrawText(g, "Loading...", Ui.Body, valueRect, Ui.WarmSand, oneLine | TextFormatFlags.VerticalCenter);
                DrawHint(g, pad, y);
                return;
            case WidgetState.Error:
                TextRenderer.DrawText(g, "Unable to load", compact ? Ui.SmallBold : Ui.BodyBold, valueRect, Ui.TrendDown, oneLine | TextFormatFlags.VerticalCenter);
                DrawHint(g, pad, y);
                return;
        }
        TextRenderer.DrawText(g, valueText, FitValueFont(g, valueText, textWidth), valueRect, Ui.Espresso, oneLine | TextFormatFlags.VerticalCenter);

        // Bottom-right: the hint while hovering, otherwise the note pill. The trend caption stops before it.
        int rightLimit = Width - pad;
        if (clickable && hover) rightLimit = DrawHint(g, pad, y) - 6;
        else if (!string.IsNullOrEmpty(note))
        {
            Size size = TextRenderer.MeasureText(g, note, Ui.SmallBold, Size.Empty, TextFormatFlags.NoPadding);
            var r = new Rectangle(Width - pad - size.Width - 16, y - 1, size.Width + 16, 20);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var path = Ui.RoundRect(r, 10);
            using var b = new SolidBrush(Ui.Cream); g.FillPath(b, path);
            TextRenderer.DrawText(g, note, Ui.SmallBold, r, Ui.CoffeeBrown,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            rightLimit = r.Left - 6;
        }

        if (trend is not null)
        {
            int x = pad;
            bool good = trend.Direction == TrendDirection.Up ^ inverseTrend;
            Color color = trend.Direction == TrendDirection.Flat ? Ui.TrendFlat : good ? Ui.TrendUp : Ui.TrendDown;
            string arrow = trend.Direction switch { TrendDirection.Up => Icons.ArrowUp, TrendDirection.Down => Icons.ArrowDown, _ => Icons.Dash };
            Icons.Draw(g, arrow, 8.5f, new Rectangle(x, y, 14, 18), color);
            x += 16;
            Size size = TextRenderer.MeasureText(g, trend.Text, Ui.SmallBold, Size.Empty, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, trend.Text, Ui.SmallBold, new Rectangle(x, y, size.Width + 2, 18), color, oneLine | TextFormatFlags.VerticalCenter);
            x += size.Width + 6;
            if (rightLimit - x > 20)
                TextRenderer.DrawText(g, trendCaption, Ui.Small, new Rectangle(x, y, rightLimit - x, 18), Ui.Muted, oneLine | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>Draws "View details →" at the bottom-right while hovering; returns its left edge (or the right edge when not shown).</summary>
    private int DrawHint(Graphics g, int pad, int y)
    {
        if (!clickable || !hover) return Width - pad;
        Size size = TextRenderer.MeasureText(g, HintText, Ui.SmallBold, Size.Empty, TextFormatFlags.NoPadding);
        var r = new Rectangle(Width - pad - size.Width, y, size.Width + 2, 18);
        TextRenderer.DrawText(g, HintText, Ui.SmallBold, r, Ui.CocoaBrown,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        return r.Left;
    }
}
