namespace BrewHaven.Domain.Models;

/// <summary>Filter for the Archive page. Type null = every type the role may see. Dates are inclusive (archived date).</summary>
public sealed class ArchiveFilter
{
    public string? Type { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}

/// <summary>
/// Read-only details of one archived record for the Archive details pop-up: a title and label / value rows
/// (a different set of rows per type), plus the archive stamp.
/// </summary>
public sealed class ArchiveDetails
{
    public string EntityType { get; set; } = "";
    public string Title { get; set; } = "";
    public string? TenantName { get; set; }
    public List<(string Label, string Value)> Fields { get; } = [];
    public DateTime? ArchivedAt { get; set; }
    public string? ArchivedBy { get; set; }
    public string? ArchiveReason { get; set; }
}

/// <summary>Result of loading the Archive page: the rows plus any shops that couldn't be read (Super Admin, other databases).</summary>
public sealed class ArchiveListResult
{
    public System.Data.DataTable Rows { get; init; } = new();
    public List<string> Warnings { get; } = [];
}
