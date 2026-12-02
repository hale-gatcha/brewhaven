namespace BrewHaven.Domain.Models;

public sealed class ConcernSummary
{
    public int Total { get; set; }
    public int Open { get; set; }
    public int InProgress { get; set; }
    public int ResolvedOrClosed { get; set; }
    public decimal? AverageRating { get; set; }
    public decimal? AverageResolutionDays { get; set; }
    public decimal ResolutionRate => Total == 0 ? 0 : Math.Round(ResolvedOrClosed * 100m / Total, 1);
}
