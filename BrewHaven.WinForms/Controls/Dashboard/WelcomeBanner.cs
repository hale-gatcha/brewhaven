using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Rounded welcome banner: Ivory to Sand Beige gradient, "Welcome back," + the role in large bold text, a subtitle,
/// the coffee picture on the right (<see cref="CoffeeArt"/>, with a drawn fallback) and a small refresh button
/// with the last update time.
/// </summary>
public sealed class WelcomeBanner : Control
{
    private string roleName = "Role";
    private string subtitle = "";
    private DateTime? lastUpdated;
    private bool refreshing;
    private bool refreshHover;
    private Rectangle refreshRect;

    private static readonly Font GreetingFont = FontHelper.Regular(12f);
    private static readonly Font RoleFont = FontHelper.Bold(24f);

    /// <summary>The refresh button was clicked.</summary>
    public event EventHandler? RefreshClicked;

    public WelcomeBanner()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Size = new Size(800, 128);
        BackColor = Ui.Background;
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string RoleName { get => roleName; set { roleName = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Subtitle { get => subtitle; set { subtitle = value ?? ""; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime? LastUpdated { get => lastUpdated; set { lastUpdated = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Refreshing { get => refreshing; set { refreshing = value; Invalidate(); } }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool over = refreshRect.Contains(e.Location);
        if (over != refreshHover) { refreshHover = over; Cursor = over ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (refreshHover) { refreshHover = false; Cursor = Cursors.Default; Invalidate(); }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left && refreshRect.Contains(e.Location) && !refreshing) RefreshClicked?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.EffectiveBack(Parent));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (Width < 20 || Height < 20) return;

        var card = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var path = Ui.RoundRect(card, 16))
        {
            using (var b = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), Ui.Ivory, Ui.SandBeige, LinearGradientMode.Horizontal))
                g.FillPath(b, path);

            // Soft decorative circles behind the picture.
            g.SetClip(path);
            using (var soft = new SolidBrush(Color.FromArgb(70, Ui.Ivory)))
            {
                g.FillEllipse(soft, Width - Height * 1.9f, -Height * 0.35f, Height * 1.2f, Height * 1.2f);
                g.FillEllipse(soft, Width - Height * 0.9f, Height * 0.45f, Height * 0.9f, Height * 0.9f);
            }
            g.ResetClip();
            using var border = new Pen(Color.FromArgb(120, Ui.SandBeige)); g.DrawPath(border, path);
        }

        // Picture on the right.
        int picSize = Height - 16;
        var pic = new Rectangle(Width - picSize - 28, 8, picSize, picSize);
        CoffeeArt.Draw(g, pic);

        // Refresh button + last update, top-right (left of the picture).
        string updated = refreshing ? "Refreshing..." : lastUpdated is DateTime t ? "Updated " + Fmt.Time(t) : "";
        Size updatedSize = TextRenderer.MeasureText(g, updated, Ui.Small, Size.Empty, TextFormatFlags.NoPadding);
        refreshRect = new Rectangle(pic.Left - 30 - updatedSize.Width - 34, 12, updatedSize.Width + 34, 26);
        if (refreshHover)
        {
            using var hp = Ui.RoundRect(refreshRect, 13);
            using var hb = new SolidBrush(Color.FromArgb(150, Ui.Ivory)); g.FillPath(hb, hp);
        }
        Icons.Draw(g, Icons.Refresh, 9.5f, new Rectangle(refreshRect.X + 8, refreshRect.Y, 18, refreshRect.Height), refreshHover ? Ui.Espresso : Ui.CocoaBrown);
        TextRenderer.DrawText(g, updated, Ui.Small, new Rectangle(refreshRect.X + 28, refreshRect.Y, updatedSize.Width + 4, refreshRect.Height), Ui.CocoaBrown,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        // Greeting
        int left = 28, textWidth = Math.Max(40, refreshRect.Left - left - 10);
        int top = Math.Max(10, (Height - 90) / 2);
        const TextFormatFlags oneLine = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, "Welcome back,", GreetingFont, new Rectangle(left, top, textWidth, 24), Ui.CocoaBrown, oneLine);
        TextRenderer.DrawText(g, roleName + "!", RoleFont, new Rectangle(left, top + 22, Math.Max(40, pic.Left - left - 10), 44), Ui.Espresso, oneLine | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, subtitle, Ui.Body, new Rectangle(left, top + 68, Math.Max(40, pic.Left - left - 10), 22), Ui.CoffeeBrown, oneLine);
    }
}
