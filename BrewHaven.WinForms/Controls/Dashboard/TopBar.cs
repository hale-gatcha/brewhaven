using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>What the bell shows: pop-up title, badge count, rows (built when the pop-up opens) and the empty message.</summary>
public sealed record NotificationFeed(string Title, int Count, IReadOnlyList<Func<ActivityListItem>> Items, string EmptyText);

/// <summary>
/// Header of the main window: page title and subtitle on the left; on the right the date, a notification bell with a red
/// count badge (click: pop-up list) and the role chip with a dropdown (Change Password, Logout). Fully painted.
/// </summary>
public sealed class TopBar : Control
{
    private string pageTitle = "";
    private string pageSubtitle = "";
    private string roleName = "";
    private string dateText = DateTime.Now.ToString("dddd, MMMM d");
    private bool bellVisible = true;
    private NotificationFeed? feed;
    private Rectangle chipRect, bellRect;
    private bool chipHover, bellHover;
    private readonly ContextMenuStrip roleMenu;
    private ToolStripDropDown? popup;
    private DateTime popupClosedAt;

    private static readonly Font TitleFont = FontHelper.SemiBold(17f);

    public event EventHandler? ChangePasswordClicked;
    public event EventHandler? LogoutClicked;

    public TopBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Dock = DockStyle.Top; Height = 84; BackColor = Ui.Header;

        roleMenu = new ContextMenuStrip { Renderer = new BrewMenuRenderer(), ShowImageMargin = true, Font = Ui.Body, Padding = new Padding(4) };
        roleMenu.Items.Add(new ToolStripMenuItem("Change Password", GlyphBitmap(Icons.Lock), (_, _) => ChangePasswordClicked?.Invoke(this, EventArgs.Empty))
            { ForeColor = Ui.Espresso, Padding = new Padding(4, 6, 4, 6) });
        roleMenu.Items.Add(new ToolStripSeparator());
        roleMenu.Items.Add(new ToolStripMenuItem("Logout", GlyphBitmap(Icons.Logout), (_, _) => LogoutClicked?.Invoke(this, EventArgs.Empty))
            { ForeColor = Ui.Espresso, Padding = new Padding(4, 6, 4, 6) });
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string PageTitle { get => pageTitle; set { pageTitle = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string PageSubtitle { get => pageSubtitle; set { pageSubtitle = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string RoleName { get => roleName; set { roleName = value ?? ""; Invalidate(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string DateText { get => dateText; set { dateText = value ?? ""; Invalidate(); } }

    /// <summary>Hide the bell (Staff).</summary>
    [Category("Appearance"), DefaultValue(true)] public bool BellVisible { get => bellVisible; set { bellVisible = value; Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public NotificationFeed? Feed { get => feed; set { feed = value; Invalidate(); } }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool chip = chipRect.Contains(e.Location), bell = bellVisible && bellRect.Contains(e.Location);
        if (chip != chipHover || bell != bellHover)
        {
            chipHover = chip; bellHover = bell;
            Cursor = chip || bell ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (chipHover || bellHover) { chipHover = bellHover = false; Cursor = Cursors.Default; Invalidate(); }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;
        if (chipRect.Contains(e.Location))
        {
            FontHelper.ApplyToAll(roleMenu);
            roleMenu.MinimumSize = new Size(chipRect.Width, 0);
            roleMenu.Show(this, new Point(chipRect.Right - Math.Max(chipRect.Width, roleMenu.PreferredSize.Width), chipRect.Bottom + 6));
        }
        else if (bellVisible && bellRect.Contains(e.Location))
        {
            // Clicking the bell while its pop-up is open closes it (the click itself closed it a moment ago).
            if ((DateTime.Now - popupClosedAt).TotalMilliseconds < 250) return;
            ShowNotifications();
        }
    }

    private void ShowNotifications()
    {
        popup?.Close();
        const int width = 380, pad = 16;
        var host = new Panel { BackColor = Color.White, Width = width, Padding = new Padding(pad, 12, pad, 12) };
        var header = new Label
        {
            Text = feed?.Title ?? "Notifications", Font = Ui.SubHeading, ForeColor = Ui.Espresso, Dock = DockStyle.Top,
            Height = 34, TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = Color.White,
        };
        var rows = (feed?.Items ?? []).Select(f => f()).ToList();
        int listHeight;
        var list = new Panel { Dock = DockStyle.Top, BackColor = Color.White };
        if (rows.Count == 0)
        {
            list.Controls.Add(new Label
            {
                Text = feed?.EmptyText ?? "Nothing new.", Dock = DockStyle.Fill, Font = Ui.Body, ForeColor = Ui.Muted,
                TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false, BackColor = Color.White,
            });
            listHeight = 70;
        }
        else
        {
            for (int i = rows.Count - 1; i >= 0; i--) { rows[i].ShowDivider = i < rows.Count - 1; list.Controls.Add(rows[i]); }
            listHeight = rows.Sum(r => r.Height);
        }
        list.Height = listHeight;
        int footerHeight = 0;
        if (feed is not null && feed.Count > rows.Count)
        {
            var footer = new Label
            {
                Text = $"Showing {rows.Count} of {feed.Count}", Dock = DockStyle.Top, Height = 26, Font = Ui.Small, ForeColor = Ui.Muted,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false, BackColor = Color.White,
            };
            host.Controls.Add(footer);
            footerHeight = footer.Height;
        }
        host.Controls.Add(list);
        host.Controls.Add(header);
        host.Height = host.Padding.Vertical + header.Height + listHeight + footerHeight;

        var dropDown = new ToolStripDropDown { Padding = Padding.Empty, DropShadowEnabled = true, BackColor = Color.White, Renderer = new BrewMenuRenderer() };
        dropDown.Items.Add(new ToolStripControlHost(host) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = host.Size });
        dropDown.Closed += (_, _) =>
        {
            popupClosedAt = DateTime.Now;
            if (ReferenceEquals(popup, dropDown)) popup = null;
            BeginInvoke(dropDown.Dispose);
        };
        popup = dropDown;
        dropDown.Show(this, new Point(Math.Max(0, bellRect.Right - width), bellRect.Bottom + 6));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Role chip (far right): avatar icon, role, chevron.
        Size roleSize = TextRenderer.MeasureText(g, roleName, Ui.BodyBold, Size.Empty, TextFormatFlags.NoPadding);
        int chipW = 8 + 30 + 10 + roleSize.Width + 10 + 14 + 12, chipH = 42;
        chipRect = new Rectangle(Width - 24 - chipW, (Height - chipH) / 2, chipW, chipH);
        using (var path = Ui.RoundRect(chipRect, chipH / 2f))
        using (var b = new SolidBrush(chipHover ? Ui.CocoaBrown : Ui.CoffeeBrown)) g.FillPath(b, path);
        Icons.DrawCircle(g, Icons.Person, 10f, new Rectangle(chipRect.X + 6, chipRect.Y + 6, 30, 30), Ui.Ivory, Ui.CoffeeBrown);
        TextRenderer.DrawText(g, roleName, Ui.BodyBold, new Rectangle(chipRect.X + 46, chipRect.Y, roleSize.Width + 4, chipH), Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        Icons.Draw(g, Icons.ChevronDown, 8f, new Rectangle(chipRect.Right - 26, chipRect.Y, 14, chipH), Ui.OnDarkMuted);

        int right = chipRect.Left - 12;
        if (bellVisible)
        {
            bellRect = new Rectangle(right - 42, (Height - 42) / 2, 42, 42);
            if (bellHover) { using var hb = new SolidBrush(Ui.CoffeeBrown); g.FillEllipse(hb, bellRect); }
            Icons.Draw(g, Icons.Bell, 13f, bellRect, Color.White);
            int count = feed?.Count ?? 0;
            if (count > 0)
            {
                string text = count > 99 ? "99+" : count.ToString();
                Size ts = TextRenderer.MeasureText(g, text, Ui.SmallBold, Size.Empty, TextFormatFlags.NoPadding);
                int bw = Math.Max(18, ts.Width + 10);
                var badge = new Rectangle(bellRect.Right - bw + 4, bellRect.Y + 2, bw, 18);
                using (var bp = Ui.RoundRect(badge, 9))
                {
                    using var bb = new SolidBrush(Ui.TrendDown); g.FillPath(bb, bp);
                    using var outline = new Pen(BackColor, 2f); g.DrawPath(outline, bp);
                }
                TextRenderer.DrawText(g, text, Ui.SmallBold, badge, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            right = bellRect.Left - 16;
        }
        else bellRect = Rectangle.Empty;

        Size dateSize = TextRenderer.MeasureText(g, dateText, Ui.BodyMedium, Size.Empty, TextFormatFlags.NoPadding);
        int dateLeft = right - dateSize.Width;
        bool showDate = dateLeft > 360;
        if (showDate)
        {
            Icons.Draw(g, Icons.Calendar, 10f, new Rectangle(dateLeft - 24, 0, 18, Height), Ui.OnDarkMuted);
            TextRenderer.DrawText(g, dateText, Ui.BodyMedium, new Rectangle(dateLeft, 0, dateSize.Width + 2, Height), Ui.OnDarkMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            right = dateLeft - 40;
        }

        int textWidth = Math.Max(20, right - 28);
        const TextFormatFlags oneLine = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, pageTitle, TitleFont, new Rectangle(28, 14, textWidth, 36), Color.White, oneLine | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, pageSubtitle, Ui.Body, new Rectangle(30, 52, textWidth, 20), Ui.OnDarkMuted, oneLine);
    }

    /// <summary>A small bitmap of a glyph for menu items.</summary>
    private static Bitmap GlyphBitmap(string glyph)
    {
        var bmp = new Bitmap(18, 18);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using var font = new Font(Icons.Family, 10f, FontStyle.Regular, GraphicsUnit.Point);
        using var brush = new SolidBrush(Ui.CoffeeBrown);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(glyph, font, brush, new RectangleF(0, 0, 18, 18), format);
        return bmp;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { popup?.Dispose(); roleMenu.Dispose(); }
        base.Dispose(disposing);
    }

    /// <summary>White menu with a Cream highlight and a soft brown border.</summary>
    private sealed class BrewMenuRenderer : ToolStripProfessionalRenderer
    {
        public BrewMenuRenderer() : base(new BrewColors()) { RoundedEdges = false; }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = Ui.Espresso;
            base.OnRenderItemText(e);
        }
    }

    private sealed class BrewColors : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color MenuBorder => Ui.Border;
        public override Color MenuItemBorder => Ui.Cream;
        public override Color MenuItemSelected => Ui.Cream;
        public override Color MenuItemSelectedGradientBegin => Ui.Cream;
        public override Color MenuItemSelectedGradientEnd => Ui.Cream;
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;
        public override Color SeparatorDark => Ui.Cream;
        public override Color SeparatorLight => Color.White;
    }
}
