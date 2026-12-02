using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Staff dashboard decorative card: the coffee picture, a handwritten-style "Keep up the great work, Ana!" and
/// "Orders you processed today" with the count. The script face is Poppins Italic (the app ships no handwriting font).
/// </summary>
public sealed class CheerCard : RoundedPanel, IDashboardWidget
{
    private string firstName = "";
    private int ordersToday;
    private WidgetState state = WidgetState.Loading;

    private static readonly Font ScriptFont = CreateItalic(FontHelper.Medium(17f));
    private static readonly Font CountFont = FontHelper.SemiBold(22f);

    private static Font CreateItalic(Font font)
    {
        try { return new Font(font, FontStyle.Italic); }
        catch (ArgumentException) { return font; }
    }

    public CheerCard()
    {
        FillColor = Ui.Ivory;
        GradientEnd = Ui.Cream;
        Radius = 12;
        Size = new Size(360, 300);
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string FirstName { get => firstName; set { firstName = value ?? ""; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int OrdersToday { get => ordersToday; set { ordersToday = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WidgetState State { get => state; set { state = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Width < 60 || Height < 60) return;

        // Picture takes the top part; text sits under it.
        int textBlock = 132;
        int picHeight = Math.Max(0, Height - textBlock - 24);
        if (picHeight > 40) CoffeeArt.Draw(g, new Rectangle(20, 18, Width - 40, picHeight));

        int y = Height - textBlock;
        string message = string.IsNullOrWhiteSpace(firstName) ? "Keep up the great work!" : $"Keep up the great work, {firstName}!";
        TextRenderer.DrawText(g, message, ScriptFont, new Rectangle(16, y, Width - 32, 54), Ui.CoffeeBrown,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

        // Divider with a small heart-like dot in the middle.
        int mid = Width / 2;
        using (var pen = new Pen(Ui.SandBeige)) { g.DrawLine(pen, mid - 70, y + 62, mid - 10, y + 62); g.DrawLine(pen, mid + 10, y + 62, mid + 70, y + 62); }
        using (var dot = new SolidBrush(Ui.WarmSand)) g.FillEllipse(dot, mid - 4, y + 58, 8, 8);

        string count = state switch { WidgetState.Ready => ordersToday.ToString("N0"), WidgetState.Error => "Unable to load", _ => "Loading..." };
        Font countFont = state == WidgetState.Ready ? CountFont : Ui.BodyBold;
        Color countColor = state == WidgetState.Error ? Ui.TrendDown : state == WidgetState.Loading ? Ui.WarmSand : Ui.Espresso;
        TextRenderer.DrawText(g, count, countFont, new Rectangle(16, y + 70, Width - 32, 36), countColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, "Orders you processed today", Ui.Small, new Rectangle(16, y + 104, Width - 32, 20), Ui.Muted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }
}
