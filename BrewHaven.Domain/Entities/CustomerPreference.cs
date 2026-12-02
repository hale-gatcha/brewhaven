namespace BrewHaven.Domain.Entities;

/// <summary>What a regular customer usually orders. Table: CustomerPreferences.</summary>
public sealed class CustomerPreference
{
    public int PreferenceId { get; set; }
    public int CustomerId { get; set; }
    public int? PreferredMenuItemId { get; set; }
    public string PreferredOrderType { get; set; } = "";
    public string? Notes { get; set; }
}
