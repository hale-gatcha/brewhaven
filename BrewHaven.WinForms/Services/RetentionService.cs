using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Retention Actions: at-risk customers and the actions taken on them, on top of <see cref="CustomerActionsRepository"/>.</summary>
public sealed class RetentionService
{
    private readonly CustomerActionsRepository actions = new();

    /// <summary>The customers a trigger flags: Inactive (no order for N+ days) or Low Satisfaction (complaint / 1-2 star rating in the last N days).</summary>
    public List<AtRiskCustomer> GetFlaggedCustomers(string triggerType, int days) => triggerType == RetentionRules.TriggerLowSatisfaction
        ? actions.GetLowSatisfactionCustomers(days)
        : actions.GetAtRiskCustomers(days);

    public List<AtRiskCustomer> GetAtRiskCustomers(int days) => actions.GetAtRiskCustomers(days);
    public int CountAtRisk(int days) => actions.CountAtRisk(days);    public List<PromoOption> GetActivePromos() => actions.GetActivePromos();
    public DateTime? GetRecentActionDate(int customerId, int days = RetentionRules.DuplicateWindowDays) => actions.GetRecentActionDate(customerId, days);
    public int Save(NewCustomerAction action) => actions.Save(action);
    public DataTable GetHistory(DateTime from, DateTime to, string? actionType) => actions.GetHistory(from, to, actionType);
    public CustomerActionDetails? GetDetails(int actionId) => actions.GetDetails(actionId);
}
