using BrewHaven.Domain.Models;

namespace BrewHaven.Domain.Rules;

/// <summary>Business rules for Retention Actions (shared by the dialog, the repository and the reports).</summary>
public static class RetentionRules
{
    public const int DefaultInactiveDays = 30;
    public const int MinReasonLength = 15;
    public const int MinBonusPoints = 1;
    public const int MaxBonusPoints = 500;
    /// <summary>Another action for the same customer within this many days asks the Manager to confirm.</summary>
    public const int DuplicateWindowDays = 7;
    /// <summary>No order this many days after the action = "No Response".</summary>
    public const int ResponseWindowDays = 30;

    public const string SendPromo = "Send Promo";
    public const string GiveBonusPoints = "Give Bonus Points";
    public const string PersonalFollowUp = "Personal Follow-up";
    public const string SpecialOffer = "Birthday/Special Offer";
    public const string Other = "Other";

    public static readonly string[] ActionTypes = [SendPromo, GiveBonusPoints, PersonalFollowUp, SpecialOffer, Other];

    // ---- Triggers: which BI signal flagged the customer ------------------------------------------
    /// <summary>No paid order for N+ days (from the Sales / Customer Retention data).</summary>
    public const string TriggerInactive = "Inactive";
    /// <summary>A complaint or a low rating in the last N days (from the Customer Sentiment / Complaints graphs).</summary>
    public const string TriggerLowSatisfaction = "Low Satisfaction";
    public static readonly string[] TriggerTypes = [TriggerInactive, TriggerLowSatisfaction];

    /// <summary>Default look-back for Low Satisfaction.</summary>
    public const int DefaultSatisfactionDays = 60;
    /// <summary>Ratings at or below this count as low: the same "Negative" band (1-2 stars) as the Sentiment graph.</summary>
    public const int LowRatingMax = 2;

    public const string Returned = "Returned";
    public const string Pending = "Pending";
    public const string NoResponse = "No Response";

    /// <summary>"No order in 45 days (last order Oct 12, 2026)"</summary>
    public static string TriggerText(int daysInactive, DateTime lastOrder) =>
        $"No order in {daysInactive} days (last order {lastOrder:MMM d, yyyy})";

    /// <summary>"2 complaints and 1 low rating (1-2 stars) in the last 60 days (latest: Wait Time, Nov 20, 2026)"</summary>
    public static string SatisfactionTriggerText(int complaints, int lowRatings, int days, DateTime latest, string? latestCategory)
    {
        var parts = new List<string>();
        if (complaints > 0) parts.Add($"{complaints} complaint{(complaints == 1 ? "" : "s")}");
        if (lowRatings > 0) parts.Add($"{lowRatings} low rating{(lowRatings == 1 ? "" : "s")} (1-{LowRatingMax} stars)");
        string latestText = string.IsNullOrWhiteSpace(latestCategory) ? $"{latest:MMM d, yyyy}" : $"{latestCategory}, {latest:MMM d, yyyy}";
        return $"{string.Join(" and ", parts)} in the last {days} days (latest: {latestText})";
    }

    /// <summary>
    /// Returned = a paid order after the action; Pending = none yet and fewer than 30 days have passed;
    /// No Response = 30 days passed with no order. (The SQL in CustomerActionsRepository applies the same rule.)
    /// </summary>
    public static string Outcome(DateTime actionDate, DateTime? firstOrderAfter, DateTime now) =>
        firstOrderAfter is not null ? Returned : (now - actionDate).TotalDays < ResponseWindowDays ? Pending : NoResponse;

    /// <summary>Retention Success Rate = Returned / (Returned + No Response). Pending actions aren't decided yet, so they're left out.</summary>
    public static decimal? SuccessRate(int returned, int noResponse) =>
        returned + noResponse == 0 ? null : Math.Round(returned * 100m / (returned + noResponse), 1);

    /// <summary>The validation message for an action, or null when it's valid.</summary>
    public static string? Validate(NewCustomerAction a)
    {
        if (a.CustomerId <= 0) return "Pick a customer.";
        if (!ActionTypes.Contains(a.ActionType)) return "Choose an Action Type.";
        if (a.ActionType == SendPromo && a.PromoId is null) return "Choose the promo to send.";
        if (a.ActionType == GiveBonusPoints && a.BonusPoints is not (>= MinBonusPoints and <= MaxBonusPoints))
            return $"Bonus Points must be between {MinBonusPoints} and {MaxBonusPoints}.";
        if ((a.Reason ?? "").Trim().Length < MinReasonLength)
            return $"Write a Reason of at least {MinReasonLength} characters explaining why this action was chosen.";
        return null;
    }
}
