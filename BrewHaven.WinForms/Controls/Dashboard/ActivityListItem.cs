using System.ComponentModel;
using System.Drawing;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// One row of a dashboard list: round icon, title, a muted second line and a date/time on the right.
/// Used for Recent Activities, Recent Complaints and the notification pop-up.
/// </summary>
public sealed class ActivityListItem : Control
{
    private string glyph = Icons.History;
    private string title = "";
    private string subtitle = "";
    private string timeText = "";
    private Color iconFore = Ui.CoffeeBrown;
    private Color iconBack = Ui.Ivory;
    private bool showDivider = true;

    public ActivityListItem()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 58; Dock = DockStyle.Top; BackColor = Color.White; TabStop = false;
    }

    public ActivityListItem(string glyph, string title, string subtitle, string timeText, Color iconFore, Color iconBack) : this()
    {
        this.glyph = glyph; this.title = title; this.subtitle = subtitle; this.timeText = timeText;
        this.iconFore = iconFore; this.iconBack = iconBack;
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Glyph { get => glyph; set { glyph = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Title { get => title; set { title = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Subtitle { get => subtitle; set { subtitle = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string TimeText { get => timeText; set { timeText = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DefaultValue(true)] public bool ShowDivider { get => showDivider; set { showDivider = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color IconFore { get => iconFore; set { iconFore = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color IconBack { get => iconBack; set { iconBack = value; Invalidate(); } }

    // ---- Factories --------------------------------------------------------------------------------

    /// <summary>Icon and colours for an ActivityLog row, picked from its ActivityType prefix.</summary>
    public static ActivityListItem FromActivity(ActivityEntry a)
    {
        (string glyph, Color fore, Color back) = a.ActivityType switch
        {
            var t when t.StartsWith("User", StringComparison.OrdinalIgnoreCase) => (Icons.AddCustomer, Ui.CoffeeBrown, Ui.Cream),
            var t when t.StartsWith("Branch", StringComparison.OrdinalIgnoreCase) => (Icons.Branches, Color.White, Ui.CocoaBrown),
            var t when t.StartsWith("Subscription", StringComparison.OrdinalIgnoreCase) => (Icons.Subscription, Color.White, Ui.WarmSand),
            var t when t.StartsWith("Login", StringComparison.OrdinalIgnoreCase) => (Icons.Person, Ui.CoffeeBrown, Ui.Ivory),
            _ => (Icons.History, Ui.CoffeeBrown, Ui.Ivory),
        };
        string by = string.Join("  ·  ", new[] { a.UserName, a.BranchName }.Where(s => !string.IsNullOrWhiteSpace(s)));
        return new ActivityListItem(glyph, a.Description, by.Length > 0 ? "by " + by : "System", Fmt.When(a.CreatedAt), fore, back);
    }

    /// <summary>A complaint or inquiry: red alert icon for complaints, a question icon for inquiries.</summary>
    public static ActivityListItem FromConcern(ConcernEntry c)
    {
        bool complaint = c.Type == "Complaint";
        return new ActivityListItem(complaint ? Icons.Warning : Icons.Question, c.Subject, $"{c.Type}  ·  {c.BranchName}  ·  {c.Status}",
            Fmt.When(c.DateSubmitted), complaint ? Ui.TrendDown : Ui.CocoaBrown, complaint ? Ui.TintDanger : Ui.Ivory);
    }

    public static ActivityListItem FromLowStock(LowStockEntry s) =>
        new(Icons.Inventory, s.ItemName, $"{s.Quantity} {s.Unit ?? "left"}  ·  reorder at {s.ReorderLevel}",
            s.Quantity == 0 ? "Out of stock" : "Low", s.Quantity == 0 ? Ui.TrendDown : Ui.CocoaBrown, s.Quantity == 0 ? Ui.TintDanger : Ui.Ivory);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.EffectiveBack(this));
        var circle = new Rectangle(0, (Height - 38) / 2, 38, 38);
        Icons.DrawCircle(g, glyph, 12f, circle, iconBack, iconFore);

        Size timeSize = TextRenderer.MeasureText(g, timeText, Ui.Small, Size.Empty, TextFormatFlags.NoPadding);
        int timeWidth = Math.Min(timeSize.Width + 4, Width / 3);
        int textLeft = circle.Right + 12, textWidth = Math.Max(10, Width - textLeft - timeWidth - 10);
        const TextFormatFlags oneLine = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, title, Ui.BodyMedium, new Rectangle(textLeft, Height / 2 - 19, textWidth, 20), Ui.Espresso, oneLine | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, subtitle, Ui.Small, new Rectangle(textLeft, Height / 2 + 1, textWidth, 18), Ui.Muted, oneLine | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, timeText, Ui.Small, new Rectangle(Width - timeWidth, 0, timeWidth, Height), Ui.Muted,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        if (showDivider) { using var p = new Pen(Ui.Cream); g.DrawLine(p, textLeft, Height - 1, Width, Height - 1); }
    }
}
