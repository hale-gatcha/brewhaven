using System.ComponentModel;
using System.Drawing;

namespace BrewHaven.WinForms.Controls.Dashboard;

/// <summary>
/// Dashboard panel: rounded white card with a title, an optional "View All →" link and a body.
/// Put a chart in the body (<see cref="SetContent"/>) or a list of rows (<see cref="SetItems"/>).
/// <see cref="State"/> shows "Loading..." or "Unable to load" over the body without touching the other panels.
/// </summary>
public class SectionPanel : RoundedPanel, IDashboardWidget
{
    private string title = "Title";
    private bool showViewAll = true;
    private bool linkHover;
    private Rectangle linkRect;
    private WidgetState state = WidgetState.Loading;
    private readonly Panel body;
    private readonly Label overlay;

    private string linkText = "View All →";   // →
    private string footerText = "";
    private static readonly Font LinkHoverFont = CreateUnderlined(Ui.BodyBold);

    private static Font CreateUnderlined(Font font)
    {
        try { return new Font(font, font.Style | FontStyle.Underline); }
        catch (ArgumentException) { return font; }
    }

    /// <summary>"View All →" was clicked.</summary>
    public event EventHandler? ViewAllClicked;

    public SectionPanel()
    {
        FillColor = Color.White;
        Radius = 12;
        Padding = new Padding(20, 56, 20, 14);
        Size = new Size(420, 300);

        body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
        typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(body, true);
        overlay = new Label
        {
            Dock = DockStyle.Fill, BackColor = Color.White, ForeColor = Ui.WarmSand, Font = Ui.Body,
            TextAlign = ContentAlignment.MiddleCenter, Text = "Loading...", UseMnemonic = false,
        };
        Controls.Add(body);
        Controls.Add(overlay);
        body.Visible = false;   // starts in the Loading state
        body.Resize += (_, _) => FitRows();
        body.VisibleChanged += (_, _) => { if (body.Visible) FitRows(); };
    }

    /// <summary>List rows that don't fit the panel's height are hidden (small windows show fewer rows instead of cutting one off).</summary>
    private void FitRows()
    {
        // Rows are docked Top and were added last-first, so display order is the reverse of Controls order.
        var rows = body.Controls.Cast<Control>().Where(c => c.Dock == DockStyle.Top).Reverse().ToList();
        int used = 0, available = body.ClientSize.Height;
        Control? lastVisible = null;
        foreach (Control row in rows)
        {
            bool fits = used + row.Height <= available || used == 0;   // always show at least one row
            if (row.Visible != fits) row.Visible = fits;
            if (fits) { used += row.Height; lastVisible = row; }
        }
        foreach (Control row in rows)
        {
            bool divider = row.Visible && row != lastVisible;
            switch (row)
            {
                case ActivityListItem a when a.ShowDivider != divider: a.ShowDivider = divider; break;
                case TopMenuListItem t when t.ShowDivider != divider: t.ShowDivider = divider; break;
                case OrderListItem o when o.ShowDivider != divider: o.ShowDivider = divider; break;
            }
        }
    }

    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)] public string Title { get => title; set { title = value ?? ""; Invalidate(); } }

    /// <summary>Text of the header link (default "View All →"; the Analytics tab uses "Export PNG").</summary>
    [Category("Appearance"), DefaultValue("View All →")]
    public string LinkText { get => linkText; set { linkText = value ?? ""; Invalidate(); } }

    /// <summary>One line under the body (the Analytics "Insight" caption). Empty = no footer.</summary>
    [Category("Appearance"), DefaultValue("")]
    public string FooterText
    {
        get => footerText;
        set
        {
            footerText = value ?? "";
            Padding = new Padding(Padding.Left, Padding.Top, Padding.Right, footerText.Length > 0 ? 46 : 14);
            Invalidate();
        }
    }

    [Category("Appearance"), DefaultValue(true)]
    public bool ShowViewAll { get => showViewAll; set { showViewAll = value; Invalidate(); } }

    /// <summary>The area under the title. Add your own controls here, or use <see cref="SetContent"/> / <see cref="SetItems"/>.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Panel Body => body;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WidgetState State
    {
        get => state;
        set
        {
            state = value;
            overlay.Text = value == WidgetState.Error ? "Unable to load" : "Loading...";
            overlay.ForeColor = value == WidgetState.Error ? Ui.TrendDown : Ui.WarmSand;
            // Only one of the two is visible, so the message never depends on z-order.
            bool ready = value == WidgetState.Ready;
            body.Visible = ready;
            overlay.Visible = !ready;
        }
    }

    /// <summary>Puts one control (such as a chart) in the body, filling it.</summary>
    public void SetContent(Control content)
    {
        if (body.Controls.Count == 1 && body.Controls[0] == content) return;
        ClearBody();
        content.Dock = DockStyle.Fill;
        body.Controls.Add(content);
    }

    /// <summary>Replaces the body with rows stacked top-down (or <paramref name="emptyText"/> when there are none).</summary>
    public void SetItems(IReadOnlyList<Control> rows, string emptyText)
    {
        body.SuspendLayout();
        ClearBody();
        if (rows.Count == 0)
        {
            body.Controls.Add(new Label
            {
                Dock = DockStyle.Fill, Text = emptyText, ForeColor = Ui.Muted, BackColor = Color.White, Font = Ui.Body,
                TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false,
            });
        }
        else
        {
            // Dock = Top stacks in reverse order of adding, so add the last row first.
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                rows[i].Dock = DockStyle.Top;
                body.Controls.Add(rows[i]);
            }
        }
        body.ResumeLayout(true);
        FitRows();
    }

    /// <summary>
    /// The card as an image for "Export PNG": its background, title and insight line, plus every chart in the body.
    /// Painted directly (not with DrawToBitmap), so exporting never disturbs the live controls.
    /// </summary>
    public Bitmap RenderToBitmap()
    {
        var bmp = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
        using var g = Graphics.FromImage(bmp);
        var e = new PaintEventArgs(g, ClientRectangle);
        OnPaintBackground(e);
        OnPaint(e);
        foreach (ChartBase chart in ChartBase.ChartsIn(body))
        {
            if (!chart.Visible || !body.Visible || chart.Width <= 0 || chart.Height <= 0 || !ChartBase.IsShownWithin(chart, this)) continue;
            using Bitmap image = chart.RenderToBitmap();
            g.DrawImage(image, ChartBase.OffsetWithin(chart, this));
        }
        return bmp;
    }

    private void ClearBody()
    {
        foreach (Control c in body.Controls.Cast<Control>().ToList()) { body.Controls.Remove(c); c.Dispose(); }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool over = showViewAll && linkRect.Contains(e.Location);
        if (over != linkHover) { linkHover = over; Cursor = over ? Cursors.Hand : Cursors.Default; Invalidate(linkRect); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (linkHover) { linkHover = false; Cursor = Cursors.Default; Invalidate(linkRect); }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (showViewAll && e.Button == MouseButtons.Left && linkRect.Contains(e.Location)) ViewAllClicked?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        int linkWidth = 0;
        if (showViewAll)
        {
            Size size = TextRenderer.MeasureText(g, linkText, Ui.BodyBold, Size.Empty, TextFormatFlags.NoPadding);
            linkRect = new Rectangle(Width - Padding.Right - size.Width - 4, 16, size.Width + 4, 26);
            Font font = linkHover ? LinkHoverFont : Ui.BodyBold;
            TextRenderer.DrawText(g, linkText, font, linkRect, linkHover ? Ui.CoffeeBrown : Ui.CocoaBrown,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            linkWidth = linkRect.Width + 12;
        }
        else linkRect = Rectangle.Empty;
        TextRenderer.DrawText(g, title, Ui.SubHeading, new Rectangle(Padding.Left, 14, Math.Max(10, Width - Padding.Horizontal - linkWidth), 30), Ui.Espresso,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

        if (footerText.Length > 0)
        {
            // Insight line: a soft Ivory strip with a bulb icon along the bottom of the card.
            var strip = new Rectangle(Padding.Left - 8, Height - 40, Width - Padding.Horizontal + 16, 28);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = Ui.RoundRect(strip, 8)) using (var b = new SolidBrush(Ui.Ivory)) g.FillPath(b, path);
            Icons.Draw(g, Icons.Insight, 9.5f, new Rectangle(strip.X + 8, strip.Y, 16, strip.Height), Ui.CocoaBrown);
            TextRenderer.DrawText(g, footerText, Ui.Small, new Rectangle(strip.X + 30, strip.Y, strip.Width - 38, strip.Height), Ui.CoffeeBrown,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }
    }
}
