using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Segmented tab switcher (e.g. "Reports | Analytics", "At-Risk Customers | Action History") in the brown palette.
/// Pages show / hide their own panels in <see cref="SelectedIndexChanged"/>.
/// </summary>
public sealed class PillTabs : Control
{
    private string[] tabs = ["Tab 1", "Tab 2"];
    private string[] glyphs = [];
    private int selectedIndex;
    private int hoverIndex = -1;
    private readonly List<Rectangle> tabRects = [];

    public event EventHandler? SelectedIndexChanged;

    public PillTabs()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 46; Font = Ui.BodyBold; Dock = DockStyle.Top; BackColor = Ui.Background;
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string[] Tabs { get => tabs; set { tabs = value ?? []; Invalidate(); } }

    /// <summary>Optional icon glyph per tab.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string[] Glyphs { get => glyphs; set { glyphs = value ?? []; Invalidate(); } }

    [Category("Behavior"), DefaultValue(0)]
    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            if (value < 0 || value >= tabs.Length || value == selectedIndex) return;
            selectedIndex = value; Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private int HitTest(Point p) => tabRects.FindIndex(r => r.Contains(p));

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = HitTest(e.Location);
        Cursor = i >= 0 && i != selectedIndex ? Cursors.Hand : Cursors.Default;
        if (i != hoverIndex) { hoverIndex = i; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hoverIndex = -1; Invalidate(); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int i = HitTest(e.Location);
        if (i >= 0) SelectedIndex = i;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.EffectiveBack(Parent));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        tabRects.Clear();
        int x = 4, h = Height - 10;
        var widths = tabs.Select((t, i) => TextRenderer.MeasureText(t, Font, Size.Empty, TextFormatFlags.NoPadding).Width + 40 + (i < glyphs.Length ? 22 : 0)).ToList();
        var outer = new RectangleF(0.5f, 0.5f, widths.Sum() + 8, h + 1);
        using (var path = Ui.RoundRect(outer, (h + 1) / 2f))
        {
            using var b = new SolidBrush(Ui.Ivory); g.FillPath(b, path);
            using var p = new Pen(Ui.Border); g.DrawPath(p, path);
        }
        for (int i = 0; i < tabs.Length; i++)
        {
            var r = new Rectangle(x, 4, widths[i], h - 7);
            tabRects.Add(r);
            bool selected = i == selectedIndex;
            if (selected || i == hoverIndex)
            {
                using var path = Ui.RoundRect(r, r.Height / 2f);
                using var b = new SolidBrush(selected ? Ui.CoffeeBrown : Ui.Cream); g.FillPath(b, path);
            }
            Color fore = selected ? Color.White : Ui.CoffeeBrown;
            int tx = r.X + 20;
            if (i < glyphs.Length)
            {
                Icons.Draw(g, glyphs[i], 10f, new Rectangle(tx, r.Y, 16, r.Height), fore);
                tx += 22;
            }
            TextRenderer.DrawText(g, tabs[i], Font, new Rectangle(tx, r.Y, r.Right - tx, r.Height), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            x += widths[i];
        }
    }
}
