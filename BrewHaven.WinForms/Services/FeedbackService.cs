using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>
/// Customer Concerns (feedback / inquiries / complaints) for all three roles, on top of <see cref="FeedbackRepository"/>,
/// which enforces the role rules (Staff log, Admin manage, Manager monitor).
/// </summary>
public sealed class FeedbackService
{
    private readonly FeedbackRepository repository = new();

    public static string[] Types => FeedbackRepository.Types;
    public static string[] Statuses => FeedbackRepository.Statuses;
    public static string[] Categories => FeedbackRepository.Categories;
    public static int MessageMinLength => FeedbackRepository.MessageMinLength;
    public static bool CurrentRoleIs(string role) => FeedbackRepository.CurrentRoleIs(role);

    // Staff
    public DataTable GetMyConcerns() => repository.GetMyConcerns();
    public DataTable GetActiveCustomers() => repository.GetActiveCustomers();
    public string? GetMyBranchName() => repository.GetMyBranchName();
    public int LogConcern(NewConcern concern) => repository.LogConcern(concern);

    // Admin / Manager
    public DataTable GetConcerns(ConcernFilter filter) => repository.GetConcerns(filter);
    public DataTable GetBranches() => repository.GetBranches();
    public ConcernDetails? GetDetails(int feedbackId) => repository.GetDetails(feedbackId);
    public void Manage(int feedbackId, string status, string? resolutionNotes, string? newInternalNote) =>
        repository.Manage(feedbackId, status, resolutionNotes, newInternalNote);
    /// <summary>Archives an entry (Admin). Returns false when it was already archived or no longer exists.</summary>
    public bool Archive(int feedbackId, string? reason)
    {
        bool archived = repository.Archive(feedbackId, reason);
        if (archived)
            ActivityLogger.Log(ActivityLogger.Archived(ArchiveRules.Feedback), $"Customer concern #{feedbackId} archived{BranchService.ReasonSuffix(reason)}");
        return archived;
    }

    // Manager monitoring
    public ConcernSummary GetSummary(ConcernFilter filter) => repository.GetSummary(filter);
    public DataTable GetCategoryBreakdown(ConcernFilter filter) => repository.GetCategoryBreakdown(filter);
    public DataTable GetRatingByCategory(ConcernFilter filter) => repository.GetRatingByCategory(filter);
    public DataTable GetRatingByBranch(ConcernFilter filter) => repository.GetRatingByBranch(filter);
    public DataTable GetTopComplaintCategories(ConcernFilter filter) => repository.GetTopComplaintCategories(filter);
    public DataTable GetNeedsAttention(ConcernFilter filter) => repository.GetNeedsAttention(filter);
    public DataTable GetTrend(ConcernFilter filter, bool monthly) => repository.GetTrend(filter, monthly);
    public DataTable GetMonitorList(ConcernFilter filter) => repository.GetMonitorList(filter);
}
