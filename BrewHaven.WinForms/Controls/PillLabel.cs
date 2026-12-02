using System.Drawing;

namespace BrewHaven.WinForms.Controls;

/// <summary>Rounded badge (Type / Status) with a slightly darker outline, so light colours still stand out on the Cream dialog.</summary>
public sealed class PillLabel : Label
{
    public PillLabel()
    {
        AutoSize = true; Font = Ui.SmallBold; Padding = new Padding(12, 6, 12, 6); Margin = new Padding(0, 2, 8, 0); UseMnemonic = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Ui.EffectiveBack(Parent));
        using var path = Ui.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), Height / 2f);
        using var fill = new SolidBrush(BackColor); g.FillPath(fill, path);
        using var pen = new Pen(ControlPaint.Dark(BackColor, 0.08f)); g.DrawPath(pen, path);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }

    private static readonly Color SandBeige = ColorTranslator.FromHtml("#D1B5A1");

    /// <summary>Colours a Type badge and a Status badge the same way everywhere.</summary>
    public static void SetConcernBadges(Label typeBadge, Label statusBadge, string type, string status)
    {
        typeBadge.Text = type.ToUpperInvariant(); typeBadge.ForeColor = Color.White;
        typeBadge.BackColor = type switch { "Complaint" => Ui.Danger, "Inquiry" => Ui.CocoaBrown, _ => Ui.CoffeeBrown };
        statusBadge.Text = status.ToUpperInvariant(); statusBadge.ForeColor = Ui.Espresso;
        statusBadge.BackColor = status switch { "Open" => Ui.WarmSand, "In Progress" => SandBeige, "Resolved" => Ui.Cream, _ => Ui.Border };
    }
}
