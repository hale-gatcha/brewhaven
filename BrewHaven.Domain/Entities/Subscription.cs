namespace BrewHaven.Domain.Entities;

/// <summary>A subscription plan with its terms and conditions. Table: Subscriptions.</summary>
public sealed class Subscription
{
    public int SubscriptionId { get; set; }
    public string Name { get; set; } = "";
    public string TermsAndConditions { get; set; } = "";
    public decimal MonthlyPrice { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public bool IsActive { get; set; }
}
