using System.ComponentModel;
using System.Drawing;

namespace BrewHaven.WinForms.Controls;

/// <summary>Sidebar navigation item with an active indicator.</summary>
public sealed class NavButton : RoundedButton
{
    private bool active;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Active { get => active; set { active = value; BaseColor = value ? Ui.SidebarActive : Ui.Sidebar; Invalidate(); } }

    public NavButton()
    {
        BaseColor = Ui.Sidebar; HoverColor = Ui.SidebarHover; PressColor = Ui.SidebarActive; TextColor = Color.White; BorderColor = Color.Empty;
        Font = Ui.BodyMedium; Height = 38; Radius = 8; Margin = new Padding(0, 1, 0, 1);
    }

    public NavButton(string text) : this() { Text = text; }

    protected override void DrawContent(Graphics g)
    {
        if (active) { using var b = new SolidBrush(Ui.Accent); using var p = Ui.RoundRect(new RectangleF(0, 9, 4, Height - 18), 2); g.FillPath(b, p); }
        var r = new Rectangle(18, 0, Width - 24, Height);
        TextRenderer.DrawText(g, Text, active ? Ui.BodyBold : Font, r, active ? Color.White : ColorTranslator.FromHtml("#E4D6CC"),
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
