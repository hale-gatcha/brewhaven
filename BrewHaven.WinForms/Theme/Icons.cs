using System.Drawing;
using System.Drawing.Text;

namespace BrewHaven.WinForms.Theme;

/// <summary>
/// Icon glyphs from "Segoe Fluent Icons" (Windows 11) or "Segoe MDL2 Assets" (Windows 10). Used ONLY for icons;
/// every piece of text stays Poppins. Both fonts share these code points.
/// </summary>
public static class Icons
{
    public static readonly string Family = PickFamily();
    private static readonly Dictionary<float, Font> Cache = new();

    // Navigation
    public const string Dashboard = "\uE80F";        // Home
    public const string Subscription = "\uE8C7";     // PaymentCard
    public const string Users = "\uE716";            // People
    public const string Feedback = "\uE8F2";         // ChatBubbles
    public const string Branches = "\uE707";         // MapPin
    public const string Reports = "\uE8A5";          // Document
    public const string History = "\uE81C";          // History
    public const string Rewards = "\uE734";          // FavoriteStar
    public const string Promotions = "\uE8EC";       // Tag
    public const string Sales = "\uE8C7";            // PaymentCard
    public const string Inventory = "\uE7B8";        // Package
    public const string AddCustomer = "\uE8FA";      // AddFriend
    public const string Order = "\uE7BF";            // ShoppingCart
    public const string ContactInfo = "\uE779";      // ContactInfo
    public const string Concerns = "\uE8BD";         // Message
    public const string Archive = "\uE8F1";          // Library (archived records)
    public const string Logout = "\uE7E8";           // PowerButton

    // Top bar, cards, lists
    public const string Bell = "\uEA8F";             // Ringer
    public const string ChevronDown = "\uE70D";
    public const string ChevronRight = "\uE76C";
    public const string Person = "\uE77B";           // Contact
    public const string Lock = "\uE72E";
    public const string Refresh = "\uE72C";
    public const string ArrowUp = "\uE74A";
    public const string ArrowDown = "\uE74B";
    public const string Dash = "\uE738";             // Remove (minus)
    public const string Warning = "\uE7BA";
    public const string Alert = "\uE783";            // Error badge
    public const string Clock = "\uE823";
    public const string Calendar = "\uE787";
    public const string Receipt = "\uE8A5";
    public const string Check = "\uE73E";
    public const string Edit = "\uE70F";
    public const string Delete = "\uE74D";
    public const string Like = "\uE8E1";
    public const string Question = "\uE897";         // Help
    public const string Insight = "\uEA80";          // Lightbulb
    public const string Retention = "\uE8F8";        // ContactPresence / heart-person
    public const string Analytics = "\uE9D2";        // AreaChart
    public const string Filter = "\uE71C";
    public const string Close = "\uE711";
    public const string Download = "\uE896";

    private static string PickFamily()
    {
        try
        {
            using var installed = new InstalledFontCollection();
            if (installed.Families.Any(f => f.Name == "Segoe Fluent Icons")) return "Segoe Fluent Icons";
        }
        catch (Exception) { /* fall through */ }
        return "Segoe MDL2 Assets";
    }

    /// <summary>The icon font at <paramref name="size"/> points (cached, never dispose it).</summary>
    public static Font Font(float size)
    {
        lock (Cache)
        {
            if (Cache.TryGetValue(size, out Font? f)) return f;
            try { f = new Font(Family, size, FontStyle.Regular, GraphicsUnit.Point); }
            catch (ArgumentException) { f = new Font("Segoe UI Symbol", size, FontStyle.Regular, GraphicsUnit.Point); }
            Cache[size] = f;
            return f;
        }
    }

    /// <summary>Draws a glyph centred in <paramref name="bounds"/>.</summary>
    public static void Draw(Graphics g, string glyph, float size, Rectangle bounds, Color color) =>
        TextRenderer.DrawText(g, glyph, Font(size), bounds, color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

    /// <summary>A filled circle with a glyph in the middle (stat cards, list items).</summary>
    public static void DrawCircle(Graphics g, string glyph, float glyphSize, Rectangle circle, Color back, Color fore)
    {
        var mode = g.SmoothingMode; g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var b = new SolidBrush(back)) g.FillEllipse(b, circle);
        g.SmoothingMode = mode;
        Draw(g, glyph, glyphSize, circle, fore);
    }
}
