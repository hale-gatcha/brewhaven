namespace BrewHaven.Domain.Models;

public sealed class UserAccount
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int? BranchId { get; set; }
    public string RoleName { get; set; } = "";
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
}
