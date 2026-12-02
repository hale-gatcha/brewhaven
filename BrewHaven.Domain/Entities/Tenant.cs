namespace BrewHaven.Domain.Entities;

/// <summary>A shop (tenant) in MasterCRM and the database it uses. Table: Tenants (MasterCRM database).</summary>
public sealed class Tenant
{
    public int TenantId { get; set; }
    public string TenantCode { get; set; } = "";
    public string ShopName { get; set; } = "";
    public string ServerName { get; set; } = "";
    public string DatabaseName { get; set; } = "";
    public string DbUser { get; set; } = "";
    public string DbPassword { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public override string ToString() => ShopName;   // shown in the login screen's Shop dropdown
}
