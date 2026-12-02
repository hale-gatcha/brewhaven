using System.Security.Cryptography;

namespace BrewHaven.Domain.Rules;

/// <summary>Business rules for orders, loyalty points and promotions.</summary>
public static class OrderRules
{
    /// <summary>Drinks in these categories come in Regular / Large.</summary>
    public static readonly HashSet<string> SizedCategories = new(StringComparer.OrdinalIgnoreCase) { "Coffee", "Non-Coffee", "Tea" };

    /// <summary>Extra charge for a Large drink.</summary>
    public const decimal LargeUpcharge = 20m;

    /// <summary>Loyalty rule: 1 point for every PHP 10 paid.</summary>
    public static int PointsFor(decimal total) => (int)Math.Floor(Math.Max(0m, total) / 10m);

    /// <summary>Discount a promotion gives on a subtotal (never more than the subtotal).</summary>
    public static decimal PromoDiscount(string discountType, decimal discountValue, decimal subtotal) =>
        Math.Min(subtotal, discountType == "Fixed" ? discountValue : decimal.Round(subtotal * discountValue / 100m, 2));

    /// <summary>A short human-friendly code, e.g. RD-261124-K7Q2.</summary>
    public static string NewCode(string prefix)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var suffix = new string(Enumerable.Range(0, 4).Select(_ => chars[RandomNumberGenerator.GetInt32(chars.Length)]).ToArray());
        return $"{prefix}-{DateTime.Now:yyMMdd}-{suffix}";
    }
}
