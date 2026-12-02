using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Clickable summary figure (the totals strip on Reports and View Sales, the Retention summary): a rounded badge that
/// shows a hand cursor, a darker border, a bolder arrow and a "View details →" tooltip while hovered. Click opens the records behind it.
/// </summary>
public sealed class KpiBadge : Control
{
    private const string Arrow = "  →";
    private bool hover;
    private readonly ToolTip tip = new() { InitialDelay = 300 };
    private bool selected;

    public KpiBadge()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Font = Ui.BodyBold;
        Cursor = Cursors.Hand;
        Margin = new Padding(0, 0, 8, 8);
        BackColor = Color.Transparent;
        Height = 34;
        tip.SetToolTip(this, "View details →");
    }

    public KpiBadge(string text) : this() { Text = text; }

    /// <summary>Drawn as the active filter (filled Coffee Brown) — used when a summary figure filters a grid.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Selected { get => selected; set { selected = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Resize(); }
    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Resize(); }

    private new void Resize()
    {
        int text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
        int arrow = TextRenderer.MeasureText(Arrow, Ui.SmallBold, Size.Empty, TextFormatFlags.NoPadding).Width;
        Width = text + arrow + 30;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) tip.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.EffectiveBack(Parent));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var path = Ui.RoundRect(r, Height / 2f))
        {
            using var b = new SolidBrush(selected ? Ui.CoffeeBrown : Ui.AccentSoft); g.FillPath(b, path);
            using var p = new Pen(hover ? Ui.CocoaBrown : selected ? Ui.CoffeeBrown : Ui.Border, hover ? 1.6f : 1f); g.DrawPath(p, path);
        }
        Color fore = selected ? Color.White : Ui.Primary;
        Size size = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(14, 0, size.Width + 2, Height), fore,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, Arrow, hover ? Ui.SmallBold : Ui.Small, new Rectangle(14 + size.Width, 0, Width - size.Width - 18, Height),
            selected ? Ui.Cream : hover ? Ui.CocoaBrown : Ui.WarmSand,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
    }
}
