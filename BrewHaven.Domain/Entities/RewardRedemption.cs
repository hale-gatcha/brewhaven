namespace BrewHaven.Domain.Entities;

/// <summary>A redemption of loyalty points for a reward or points promo. Table: RewardRedemptions.</summary>
public sealed class RewardRedemption
{
    public int RedemptionId { get; set; }
    public int CustomerId { get; set; }
    public int? RewardId { get; set; }
    public int? PromotionId { get; set; }
    public int PointsRedeemed { get; set; }
    public DateTime RedeemedAt { get; set; }
    public int? OrderId { get; set; }
    public string? RedemptionCode { get; set; }
    public int? ProcessedByUserId { get; set; }
}
