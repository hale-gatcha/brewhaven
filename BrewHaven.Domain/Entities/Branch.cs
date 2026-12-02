namespace BrewHaven.Domain.Entities;

/// <summary>A physical store (branch) of the shop. Table: Branches.</summary>
public sealed class Branch
{
    public int BranchId { get; set; }
    public string BranchName { get; set; } = "";
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; }
    public int? ManagerUserId { get; set; }
}
