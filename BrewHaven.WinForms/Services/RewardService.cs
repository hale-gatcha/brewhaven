using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Redeem Rewards, on top of <see cref="RewardRepository"/>.</summary>
public sealed class RewardService
{
    private readonly RewardRepository repository = new();

    public DataTable GetCustomers() => repository.GetCustomersWithPoints();
    public DataTable GetAvailable() => repository.GetAvailable();
    public DataTable GetHistory(DateTime from, DateTime to) => repository.GetHistory(from, to);

    /// <summary>Redeems for the signed-in user. Throws <see cref="InvalidOperationException"/> with the reason when it can't.</summary>
    public (string Code, int RemainingPoints) Redeem(int customerId, string kind, int itemId, int points) =>
        repository.Redeem(customerId, kind, itemId, points, Session.CurrentUser?.UserId);
}
