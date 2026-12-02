namespace BrewHaven.Domain.Entities;

/// <summary>A user role: Super Admin, Admin, Manager or Staff. Table: Roles.</summary>
public sealed class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
}
