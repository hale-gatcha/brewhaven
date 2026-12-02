using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Subscription and T&amp;C: what the subscription screens need, on top of <see cref="SubscriptionRepository"/>.</summary>
public sealed class SubscriptionService
{
    private readonly SubscriptionRepository repository = new();

    public DataTable GetList() => repository.GetList();
    public Subscription? Get(int subscriptionId) => repository.GetById(subscriptionId);
    public bool NameExists(string name, int excludeSubscriptionId) => repository.NameExists(name, excludeSubscriptionId);

    /// <summary>Inserts a new plan (SubscriptionId 0) or updates an existing one. Returns false when the plan no longer exists.</summary>
    public bool Save(Subscription subscription)
    {
        if (subscription.SubscriptionId == 0)
        {
            repository.Insert(subscription);
            ActivityLogger.Log(ActivityLogger.SubscriptionCreated, $"New subscription plan: {subscription.Name}");
            return true;
        }
        Subscription? before = repository.GetById(subscription.SubscriptionId);
        bool saved = repository.Update(subscription);
        if (saved)
        {
            // Moving the end date later counts as a renewal; any other change is an update.
            if (before is not null && subscription.EndsAt.Date > before.EndsAt.Date)
                ActivityLogger.Log(ActivityLogger.SubscriptionRenewed, $"Subscription renewed: {subscription.Name} (until {subscription.EndsAt:MMM d, yyyy})");
            else
                ActivityLogger.Log(ActivityLogger.SubscriptionUpdated, $"Subscription updated: {subscription.Name}");
        }
        return saved;
    }

    /// <summary>Archives a plan. Returns false when it was already archived or no longer exists.</summary>
    public bool Archive(int subscriptionId, string? reason)
    {
        string? name = repository.GetById(subscriptionId)?.Name;
        bool archived = repository.Archive(subscriptionId, reason);
        if (archived)
            ActivityLogger.Log(ActivityLogger.Archived(ArchiveRules.Subscription),
                $"Subscription plan archived: {name ?? "#" + subscriptionId}{BranchService.ReasonSuffix(reason)}");
        return archived;
    }
}
