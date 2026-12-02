namespace BrewHaven.Domain.Entities;

/// <summary>A discount campaign (percentage or fixed, optionally for points / one branch). Table: Promotions.</summary>
public sealed class Promotion
{
    public int PromotionId { get; set; }
    public string PromotionName { get; set; } = "";
    public string? Description { get; set; }
    public decimal DiscountPercent { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public string DiscountType { get; set; } = "";
    public decimal? DiscountValue { get; set; }
    public int? PointsRequired { get; set; }
    public int? BranchId { get; set; }
}
