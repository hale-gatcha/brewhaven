namespace BrewHaven.Domain.Entities;

/// <summary>A loyalty reward customers redeem with points. Table: Rewards.</summary>
public sealed class Reward
{
    public int RewardId { get; set; }
    public string RewardName { get; set; } = "";
    public int PointsRequired { get; set; }
    public decimal DiscountValue { get; set; }
    public bool IsActive { get; set; }
}
