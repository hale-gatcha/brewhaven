using System.Drawing;

namespace BrewHaven.WinForms.Controls;

/// <summary>Dark espresso panel with the brand mark and tagline.</summary>
public sealed class BrandPanel : Panel
{
    private static readonly Image? Logo = LoadLogo();

    private static Image? LoadLogo()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", "logo.jpeg");
        if (!File.Exists(path)) return null;
        // Load via a memory copy so the file isn't locked while the app runs.
        using var ms = new MemoryStream(File.ReadAllBytes(path));
        using var src = Image.FromStream(ms);
        return new Bitmap(src);
    }

    /// <summary>Square region around the round emblem (logo.jpeg is 1701x1632 with a white border).</summary>
    private static Rectangle LogoCrop(Image img)
    {
        int cx = img.Width * 855 / 1701, cy = img.Height * 790 / 1632, r = img.Width * 640 / 1701;
        return new Rectangle(cx - r, cy - r, r * 2, r * 2);
    }

    /// <summary>Draws the circular brand badge (cropped from logo.jpeg) into <paramref name="dest"/>. Shared by the login panel and the sidebar.</summary>
    public static void DrawLogo(Graphics g, Rectangle dest)
    {
        if (Logo is null) return;
        var state = g.Save();
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
        using var clip = new System.Drawing.Drawing2D.GraphicsPath();
        clip.AddEllipse(dest);
        g.SetClip(clip);
        g.DrawImage(Logo, dest, LogoCrop(Logo), GraphicsUnit.Pixel);
        g.Restore(state);
    }

    public BrandPanel() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Ui.Sidebar; }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        // Soft decorative circles
        using (var b = new SolidBrush(Color.FromArgb(28, Ui.Accent))) { g.FillEllipse(b, Width - 220, -90, 320, 320); g.FillEllipse(b, -120, Height - 200, 300, 300); }
        // Logo: circular badge cropped from logo.jpeg
        const int size = 170;
        var dest = new Rectangle((Width - size) / 2, 36, size, size);
        DrawLogo(g, dest);
        var center = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, "Brew Haven", Ui.Display, new Rectangle(0, dest.Bottom + 18, Width, 50), Color.White, center);
        TextRenderer.DrawText(g, "COFFEE SHOP", Ui.SmallBold, new Rectangle(0, dest.Bottom + 72, Width, 20), Ui.Accent, center);
        var r = new Rectangle(46, Height - 120, Width - 92, 80);
        TextRenderer.DrawText(g, "Orders, customers, rewards and reports all in one place.", Ui.Body, r, Ui.OnDarkMuted,
            TextFormatFlags.WordBreak | TextFormatFlags.Left);
    }
}
