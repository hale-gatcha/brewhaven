using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Theme;

/// <summary>Shared theme: palette, fonts, grid row-button pills and small drawing helpers. Controls live in Controls/.</summary>
public static class Ui
{
    // ---- Brand palette -------------------------------------------------
    public static readonly Color Espresso      = ColorTranslator.FromHtml("#381C08"); // sidebar; text on light backgrounds
    public static readonly Color DarkChocolate = ColorTranslator.FromHtml("#46220A"); // header; grid header
    public static readonly Color CoffeeBrown   = ColorTranslator.FromHtml("#53290B"); // primary buttons
    public static readonly Color CocoaBrown    = ColorTranslator.FromHtml("#885734"); // primary button hover
    public static readonly Color WarmSand      = ColorTranslator.FromHtml("#AE7D5A"); // accent
    public static readonly Color SandBeige     = ColorTranslator.FromHtml("#D1B5A1"); // selected grid row; banner gradient end
    public static readonly Color Cream         = ColorTranslator.FromHtml("#E8DAD0"); // page / dialog background
    public static readonly Color Ivory         = ColorTranslator.FromHtml("#F3ECE7"); // cards, inputs, grid rows
    public static readonly Color Amber         = ColorTranslator.FromHtml("#E8A33D"); // active sidebar item only

    // ---- Dashboard: trend text and donut chart only --------------------
    public static readonly Color TrendUp   = ColorTranslator.FromHtml("#2E7D32"); // green
    public static readonly Color TrendDown = ColorTranslator.FromHtml("#C62828"); // red
    public static readonly Color TrendFlat = ColorTranslator.FromHtml("#8A8A8A"); // gray

    // ---- Semantic colours (what the rest of the UI uses) ---------------
    public static readonly Color Background   = Cream;
    public static readonly Color Surface      = Ivory;
    public static readonly Color SurfaceAlt   = Cream;   // alternating grid rows (Ivory / Cream)
    public static readonly Color Border       = ColorTranslator.FromHtml("#D6C1B1");
    public static readonly Color Sidebar      = Espresso;
    public static readonly Color SidebarHover = DarkChocolate;
    public static readonly Color SidebarActive= CoffeeBrown;
    public static readonly Color Header       = DarkChocolate;
    public static readonly Color GridHeader   = DarkChocolate;
    public static readonly Color Primary      = CoffeeBrown;
    public static readonly Color PrimaryHover = CocoaBrown;
    public static readonly Color PrimaryPress = DarkChocolate;
    public static readonly Color Accent       = WarmSand;
    public static readonly Color AccentSoft   = ColorTranslator.FromHtml("#E2CCBB");
    public static readonly Color Text         = Espresso;
    public static readonly Color Muted        = ColorTranslator.FromHtml("#77594A");
    public static readonly Color OnDarkMuted  = ColorTranslator.FromHtml("#D2BCAB");
    public static readonly Color Danger       = ColorTranslator.FromHtml("#A63A24");
    public static readonly Color DangerHover  = ColorTranslator.FromHtml("#C9583F");
    public static readonly Color Selection    = ColorTranslator.FromHtml("#DCC3AF");

    // Status tints for grid rows
    public static readonly Color TintWarn    = ColorTranslator.FromHtml("#FBEBD8");
    public static readonly Color TintInfo    = ColorTranslator.FromHtml("#E9F0F8");
    public static readonly Color TintSuccess = ColorTranslator.FromHtml("#E6F2E8");
    public static readonly Color TintDanger  = ColorTranslator.FromHtml("#FBE1DA");

    // Legacy name kept so older code still compiles
    public static Color CocoaHover => CocoaBrown;

    // ---- Fonts: Poppins via FontHelper (Segoe UI if it can't be loaded) --
    public static readonly Font Body       = FontHelper.Regular(9.5f);
    public static readonly Font BodyMedium = FontHelper.Medium(9.5f);
    public static readonly Font BodyBold   = FontHelper.SemiBold(9.5f);
    public static readonly Font Small      = FontHelper.Regular(8.5f);
    public static readonly Font SmallBold  = FontHelper.SemiBold(8.25f);
    public static readonly Font Heading    = FontHelper.SemiBold(17f);
    public static readonly Font SubHeading = FontHelper.SemiBold(11.5f);
    public static readonly Font Display    = FontHelper.Bold(24f);

    // ---- Grid row buttons (DataGridViewButtonColumns declared in the designer, painted as pills) ----
    public enum RowButtonStyle { Primary, Secondary, Danger }

    /// <summary>A pill button drawn in its own grid column (see <see cref="AddRowButtons"/>).</summary>
    public sealed record RowButton(string Name, string Text, RowButtonStyle Style, int Width = 88);

    /// <summary>
    /// Turns the DataGridViewButtonColumns declared in the designer into pill buttons. Set each column's Tag in the designer
    /// to "Primary", "Secondary" or "Danger" (default Secondary). The columns stay at the right end of the grid after binding.
    /// </summary>
    public static void StyleRowButtons(DataGridView grid)
    {
        var columns = grid.Columns.OfType<DataGridViewButtonColumn>().Where(c => c.Tag is not RowButton).ToList();
        if (columns.Count == 0) return;
        foreach (var c in columns)
        {
            var style = (c.Tag as string) switch { "Primary" => RowButtonStyle.Primary, "Danger" => RowButtonStyle.Danger, _ => RowButtonStyle.Secondary };
            c.Tag = new RowButton(c.Name, c.Text ?? "", style, c.Width);
            c.UseColumnTextForButtonValue = true; c.FlatStyle = FlatStyle.Flat; c.HeaderText = "";
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None; c.Resizable = DataGridViewTriState.False;
        }
        grid.DataBindingComplete += (_, _) =>
        {
            for (int i = 0; i < columns.Count; i++) columns[i].DisplayIndex = grid.Columns.Count - columns.Count + i;
        };
        grid.CellPainting -= PaintRowAction; grid.CellPainting += PaintRowAction;
        grid.CellMouseMove += (_, e) =>
            grid.Cursor = e.RowIndex >= 0 && IsRowButton(grid, e.ColumnIndex) ? Cursors.Hand : Cursors.Default;
        grid.MouseLeave += (_, _) => grid.Cursor = Cursors.Default;
    }

    /// <summary>True when the column is one of the pill-button columns styled by <see cref="StyleRowButtons"/>.</summary>
    public static bool IsRowButton(DataGridView grid, int columnIndex) =>
        columnIndex >= 0 && columnIndex < grid.Columns.Count && grid.Columns[columnIndex].Tag is RowButton;

    private static void PaintRowAction(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null) return;
        if (grid.Columns[e.ColumnIndex].Tag is not RowButton button) return;

        // Button cells use the same light-brown highlight as the rest of the selected row; the pills themselves never change.
        bool rowSelected = (e.State & DataGridViewElementStates.Selected) != 0;
        using (var back = new SolidBrush(rowSelected ? GridStyler.SelectedBack : GridStyler.RowBack)) e.Graphics.FillRectangle(back, e.CellBounds);
        e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
        var r = new RectangleF(e.CellBounds.X + 6, e.CellBounds.Y + 6, e.CellBounds.Width - 12, e.CellBounds.Height - 12);
        var (fill, border, text) = button.Style switch
        {
            RowButtonStyle.Primary => (Primary, Color.Empty, Color.White),
            RowButtonStyle.Danger => (Surface, Danger, Danger),
            _ => (Surface, Primary, Primary)
        };
        var g = e.Graphics; var oldMode = g.SmoothingMode; g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var path = RoundRect(r, 6))
        {
            using var brush = new SolidBrush(fill); g.FillPath(brush, path);
            if (!border.IsEmpty) { using var pen = new Pen(border); g.DrawPath(pen, path); }
        }
        g.SmoothingMode = oldMode;
        TextRenderer.DrawText(g, button.Text, SmallBold, Rectangle.Round(r), text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        e.Handled = true;
    }

    /// <summary>Dialogs opened from a page hosted inside the dashboard are owned by the dashboard window.</summary>
    public static IWin32Window DialogOwner(Control page) => page.TopLevelControl ?? (IWin32Window)page;

    /// <summary>Small rounded "badge" label, used for summary figures above grids.</summary>
    public static Label Badge(string text) => new()
    {
        Text = text, AutoSize = true, Font = BodyBold, ForeColor = Primary, BackColor = AccentSoft,
        Padding = new Padding(12, 6, 12, 6), Margin = new Padding(0, 0, 8, 8), UseMnemonic = false
    };

    /// <summary>Builds a DataView.RowFilter that matches <paramref name="term"/> anywhere in any of the columns.</summary>
    public static string ContainsFilter(string term, params string[] columns)
    {
        term = term.Trim();
        if (term.Length == 0) return "";
        var escaped = new System.Text.StringBuilder();
        foreach (char ch in term)
        {
            if (ch is '*' or '%' or '[' or ']') escaped.Append('[').Append(ch).Append(']');
            else if (ch == '\'') escaped.Append("''");
            else escaped.Append(ch);
        }
        return string.Join(" OR ", columns.Select(c => $"CONVERT([{c}], 'System.String') LIKE '%{escaped}%'"));
    }

    // ---- Drawing -------------------------------------------------------
    public static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0) { path.AddRectangle(r); return path; }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>Background colour of the nearest ancestor that actually paints one.</summary>
    internal static Color EffectiveBack(Control? c)
    {
        while (c != null) { if (c.BackColor.A == 255) return c.BackColor; c = c.Parent; }
        return Background;
    }
}
