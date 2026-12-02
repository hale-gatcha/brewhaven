using System.ComponentModel;
using System.Drawing;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>Sidebar item: icon glyph + text. The active item is a rounded amber (#E8A33D) highlight with white text.</summary>
public sealed class SidebarButton : RoundedButton
{
    private bool active;
    private string glyph = Icons.Dashboard;
    private static readonly Color IdleText = ColorTranslator.FromHtml("#E4D6CC");

    public SidebarButton()
    {
        Radius = 10; Height = 42; Margin = new Padding(0, 2, 0, 2);
        Font = Ui.BodyMedium;
        ApplyColors();
    }

    public SidebarButton(string text, string glyph) : this()
    {
        Text = text; this.glyph = glyph;
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Glyph { get => glyph; set { glyph = value ?? ""; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Active { get => active; set { active = value; ApplyColors(); Invalidate(); } }

    /// <summary>Lookup key of the page this item opens (set by the shell).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PageKey { get; set; } = "";

    private int badgeCount;

    /// <summary>Small count pill at the right end (e.g. archived records); 0 hides it. Shows "99+" above 99.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int BadgeCount { get => badgeCount; set { if (badgeCount != value) { badgeCount = Math.Max(0, value); Invalidate(); } } }

    private void ApplyColors()
    {
        BaseColor = active ? Ui.Amber : Ui.Sidebar;
        HoverColor = active ? Ui.Amber : Ui.SidebarHover;
        PressColor = active ? Ui.Amber : Ui.CoffeeBrown;
        TextColor = Color.White; BorderColor = Color.Empty;
    }

    protected override void DrawContent(Graphics g)
    {
        Color color = active ? Color.White : IdleText;
        Icons.Draw(g, glyph, 11f, new Rectangle(14, 0, 22, Height), color);
        int badgeWidth = 0;
        if (badgeCount > 0)
        {
            string text = badgeCount > 99 ? "99+" : badgeCount.ToString();
            badgeWidth = Math.Max(22, TextRenderer.MeasureText(text, Ui.SmallBold).Width + 8);
            var pill = new RectangleF(Width - badgeWidth - 10, (Height - 20) / 2f, badgeWidth, 20);
            var oldMode = g.SmoothingMode; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = Ui.RoundRect(pill, 10))
            using (var brush = new SolidBrush(active ? Ui.Espresso : Ui.WarmSand))
                g.FillPath(brush, path);
            g.SmoothingMode = oldMode;
            TextRenderer.DrawText(g, text, Ui.SmallBold, Rectangle.Round(pill), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            badgeWidth += 10;
        }
        TextRenderer.DrawText(g, Text, active ? Ui.BodyBold : Font, new Rectangle(46, 0, Width - 52 - badgeWidth, Height), color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
