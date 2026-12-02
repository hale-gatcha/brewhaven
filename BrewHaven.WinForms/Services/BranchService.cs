using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Manage Branches: what the Branch screens need, on top of <see cref="BranchRepository"/>.</summary>
public sealed class BranchService
{
    private readonly BranchRepository repository = new();

    public DataTable GetList() => repository.GetList();
    public Branch? Get(int branchId) => repository.GetById(branchId);
    public DataTable GetManagerOptions(int? currentManagerId) => repository.GetManagerOptions(currentManagerId);
    public bool NameExists(string name, int excludeBranchId) => repository.NameExists(name, excludeBranchId);

    /// <summary>Inserts a new branch (BranchId 0) or updates an existing one. Returns false when the branch no longer exists.</summary>
    public bool Save(Branch branch)
    {
        if (branch.BranchId == 0)
        {
            repository.Insert(branch);
            ActivityLogger.Log(ActivityLogger.BranchCreated, $"New branch added: {branch.BranchName}");
            return true;
        }
        bool saved = repository.Update(branch);
        if (saved) ActivityLogger.Log(ActivityLogger.BranchUpdated, $"Branch updated: {branch.BranchName}", branch.BranchId);
        return saved;
    }

    /// <summary>
    /// Active things still linked to a branch (users, inventory items, feedback and orders on record), for the warning shown
    /// before archiving, or null when nothing is linked. Archiving never breaks these links.
    /// </summary>
    public string? GetActiveLinks(int branchId)
    {
        var (users, orders, inventory, feedback) = repository.GetLinkedCounts(branchId);
        var linked = new List<string>();
        if (users > 0) linked.Add($"{users} active user(s)");
        if (inventory > 0) linked.Add($"{inventory} inventory item(s)");
        if (feedback > 0) linked.Add($"{feedback} feedback entr(ies)");
        if (orders > 0) linked.Add($"{orders} order(s) on record");
        return linked.Count == 0 ? null : string.Join(", ", linked);
    }

    /// <summary>Archives a branch. Returns false when it was already archived or no longer exists.</summary>
    public bool Archive(int branchId, string? reason)
    {
        string? name = repository.GetById(branchId)?.BranchName;
        bool archived = repository.Archive(branchId, reason);
        if (archived)
            ActivityLogger.Log(ActivityLogger.Archived(ArchiveRules.Branch), $"Branch archived: {name ?? "#" + branchId}{ReasonSuffix(reason)}", branchId);
        return archived;
    }

    internal static string ReasonSuffix(string? reason) => string.IsNullOrWhiteSpace(reason) ? "" : $" (reason: {reason.Trim()})";
}
