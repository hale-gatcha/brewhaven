using System.Drawing;
using System.Drawing.Drawing2D;

namespace BrewHaven.WinForms.Theme;

/// <summary>
/// The coffee cup picture used by the welcome banner and the Staff card. Loaded once from Assets\coffee-cup.png next to the
/// .exe (drop your own PNG there; it is copied to the output folder). When it is missing or unreadable, a cup is drawn
/// with GDI+ in the brown palette instead, so the dashboards never break over a missing image.
/// </summary>
public static class CoffeeArt
{
    private static readonly Lazy<Image?> CupImage = new(LoadImage);

    public static Image? Image => CupImage.Value;

    private static Image? LoadImage()
    {
        foreach (string name in new[] { "coffee-cup.png", "coffee-cup.jpg", "coffee.png" })
        {
            Image? img = LoadUnlocked(Path.Combine(AppContext.BaseDirectory, "Assets", name));
            if (img is not null) return img;
        }
        return null;
    }

    /// <summary>Reads an image into memory (so the file is not locked). Returns null when missing or not an image.</summary>
    public static Image? LoadUnlocked(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        try
        {
            if (!Path.IsPathRooted(path)) path = Path.Combine(AppContext.BaseDirectory, path);
            if (!File.Exists(path)) return null;
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var loaded = System.Drawing.Image.FromStream(stream);
            return new Bitmap(loaded);
        }
        catch (Exception) { return null; }
    }

    /// <summary>Draws the coffee image (or the fallback cup) fitted inside <paramref name="area"/>, keeping its aspect ratio.</summary>
    public static void Draw(Graphics g, Rectangle area)
    {
        if (area.Width < 8 || area.Height < 8) return;
        if (Image is Image img)
        {
            float scale = Math.Min(area.Width / (float)img.Width, area.Height / (float)img.Height);
            int w = (int)(img.Width * scale), h = (int)(img.Height * scale);
            var dest = new Rectangle(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h);
            var mode = g.InterpolationMode; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, dest);
            g.InterpolationMode = mode;
            return;
        }
        DrawCup(g, area, Ui.CoffeeBrown, Ui.Ivory, Ui.WarmSand);
    }

    /// <summary>A simple cup with saucer and steam, fitted in <paramref name="area"/> (also used for the sidebar logo).</summary>
    public static void DrawCup(Graphics g, RectangleF area, Color cup, Color highlight, Color steam)
    {
        var oldMode = g.SmoothingMode; g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Min(area.Width, area.Height);
        float x = area.X + (area.Width - s) / 2, y = area.Y + (area.Height - s) / 2;

        // Steam: three soft S-curves.
        using (var steamPen = new Pen(steam, Math.Max(1.5f, s * 0.045f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            for (int i = 0; i < 3; i++)
            {
                float sx = x + s * (0.30f + i * 0.13f);
                g.DrawBezier(steamPen, sx, y + s * 0.36f, sx - s * 0.06f, y + s * 0.26f, sx + s * 0.06f, y + s * 0.18f, sx, y + s * 0.06f);
            }
        }

        // Saucer
        using (var b = new SolidBrush(ControlPaint.Dark(cup, 0.05f)))
            g.FillEllipse(b, x + s * 0.08f, y + s * 0.82f, s * 0.80f, s * 0.12f);

        // Cup body (rounded bottom)
        var body = new RectangleF(x + s * 0.16f, y + s * 0.40f, s * 0.56f, s * 0.46f);
        using (var path = new GraphicsPath())
        {
            float l = body.Left, r = body.Right, t = body.Top, btm = body.Bottom, w = body.Width, h = body.Height;
            path.AddLine(l, t, r, t);
            path.AddBezier(r, t, r, btm - h * 0.35f, r - w * 0.12f, btm, r - w * 0.30f, btm);
            path.AddLine(r - w * 0.30f, btm, l + w * 0.30f, btm);
            path.AddBezier(l + w * 0.30f, btm, l + w * 0.12f, btm, l, btm - h * 0.35f, l, t);
            path.CloseFigure();
            using var b = new SolidBrush(cup); g.FillPath(b, path);
        }

        // Handle
        using (var handlePen = new Pen(cup, Math.Max(2f, s * 0.07f)))
            g.DrawArc(handlePen, body.Right - s * 0.06f, body.Top + body.Height * 0.12f, s * 0.20f, body.Height * 0.48f, -90, 180);

        // Rim highlight
        using (var b = new SolidBrush(Color.FromArgb(150, highlight)))
            g.FillEllipse(b, body.Left + s * 0.02f, body.Top - s * 0.035f, body.Width - s * 0.04f, s * 0.07f);

        g.SmoothingMode = oldMode;
    }
}
