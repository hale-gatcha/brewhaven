namespace BrewHaven.Domain.Models;

/// <summary>
/// A customer flagged by a retention trigger: <c>Inactive</c> (at least one paid order, none for the chosen number of days)
/// or <c>Low Satisfaction</c> (a complaint or a 1-2 star rating in the chosen number of days).
/// <see cref="TriggerDetail"/> is the evidence shown to the Manager and saved with the action.
/// </summary>
public sealed record AtRiskCustomer(
    int CustomerId, string CustomerCode, string FullName, string? Contact, string? Email,
    DateTime LastOrderDate, int DaysInactive, int TotalOrders, decimal TotalSpent, int LoyaltyPoints,
    DateTime? LastActionDate, string? LastActionType,
    string TriggerType, string TriggerDetail);

/// <summary>What the Manager entered in the Take Action dialog.</summary>
public sealed class NewCustomerAction
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string TriggerType { get; set; } = "Inactive";
    public string TriggerDetail { get; set; } = "";
    public int DaysInactive { get; set; }
    public DateTime? LastOrderDate { get; set; }
    public string ActionType { get; set; } = "";
    public int? PromoId { get; set; }
    public int? BonusPoints { get; set; }
    public string Reason { get; set; } = "";
}

/// <summary>One saved retention action with its computed Outcome (for the details pop-up).</summary>
public sealed record CustomerActionDetails(
    int ActionId, DateTime ActionDate, string CustomerName, string? CustomerCode, string? Contact, string BranchName,
    string TriggerType, string TriggerDetail, int DaysInactive, DateTime? LastOrderDate, string ActionType,
    string? PromoName, int? BonusPoints, string Reason, string CreatedBy, string Outcome, DateTime? ReturnedOn);

/// <summary>Promo choices for "Send Promo".</summary>
public sealed record PromoOption(int PromotionId, string Name, string Detail)
{
    public override string ToString() => $"{Name}  ({Detail})";
}
