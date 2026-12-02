namespace BrewHaven.Domain.Models;

public sealed class ConcernFilter
{
    public DateTime? From { get; set; }           // inclusive
    public DateTime? To { get; set; }             // inclusive (the whole day)
    public int BranchId { get; set; }             // 0 = all branches
    public string? Type { get; set; }
    public string? Status { get; set; }
    public string? Category { get; set; }
}
