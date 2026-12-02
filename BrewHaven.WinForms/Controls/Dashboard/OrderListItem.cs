using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>Recent Orders row: receipt icon, order number (#ORD-1024), time and customer, total, and an Order Type badge (Dine-in / Takeout).</summary>
public sealed class OrderListItem : Control
{
    private string orderNumber = "#ORD-0000";
    private string detail = "";
    private string amount = "";
    private string orderType = "Dine-In";
    private bool showDivider = true;

    public OrderListItem()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 56; Dock = DockStyle.Top; BackColor = Color.White; TabStop = false;
    }

    public OrderListItem(RecentOrderEntry order) : this()
    {
        orderNumber = Fmt.OrderNumber(order.OrderId);
        detail = $"{Fmt.Time(order.OrderDate)}  ·  {order.CustomerName}";
        amount = Fmt.Peso2(order.Total);
        orderType = order.OrderType;
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string OrderNumber { get => orderNumber; set { orderNumber = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Detail { get => detail; set { detail = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Amount { get => amount; set { amount = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string OrderType { get => orderType; set { orderType = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DefaultValue(true)] public bool ShowDivider { get => showDivider; set { showDivider = value; Invalidate(); } }

    private bool IsTakeout => orderType.Equals("Takeout", StringComparison.OrdinalIgnoreCase);
    private string BadgeText => IsTakeout ? "Takeout" : "Dine-in";

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Ui.EffectiveBack(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var circle = new Rectangle(0, (Height - 38) / 2, 38, 38);
        Icons.DrawCircle(g, Icons.Order, 12f, circle, Ui.Ivory, Ui.CoffeeBrown);

        // Badge on the far right, amount to its left.
        Size badgeText = TextRenderer.MeasureText(g, BadgeText, Ui.SmallBold, Size.Empty, TextFormatFlags.NoPadding);
        var badge = new Rectangle(Width - badgeText.Width - 26, (Height - 24) / 2, badgeText.Width + 24, 24);
        using (var path = Ui.RoundRect(badge, 12))
        using (var b = new SolidBrush(IsTakeout ? Ui.SandBeige : Ui.DarkChocolate)) g.FillPath(b, path);
        TextRenderer.DrawText(g, BadgeText, Ui.SmallBold, badge, IsTakeout ? Ui.Espresso : Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

        Size amountSize = TextRenderer.MeasureText(g, amount, Ui.BodyBold, Size.Empty, TextFormatFlags.NoPadding);
        int amountLeft = badge.Left - amountSize.Width - 14;
        int textLeft = circle.Right + 12, textWidth = Math.Max(10, amountLeft - textLeft - 8);
        if (amountLeft > textLeft + 60)
            TextRenderer.DrawText(g, amount, Ui.BodyBold, new Rectangle(amountLeft, 0, amountSize.Width + 2, Height), Ui.Espresso,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        else textWidth = Math.Max(10, badge.Left - textLeft - 8);

        const TextFormatFlags oneLine = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter;
        TextRenderer.DrawText(g, orderNumber, Ui.BodyBold, new Rectangle(textLeft, Height / 2 - 19, textWidth, 20), Ui.Espresso, oneLine);
        TextRenderer.DrawText(g, detail, Ui.Small, new Rectangle(textLeft, Height / 2 + 1, textWidth, 18), Ui.Muted, oneLine);
        if (showDivider) { using var p = new Pen(Ui.Cream); g.DrawLine(p, textLeft, Height - 1, Width, Height - 1); }
    }
}
