namespace BrewHaven.Domain.Entities;

/// <summary>A walk-in customer with loyalty points. Table: Customers.</summary>
public sealed class Customer
{
    public int CustomerId { get; set; }
    public string FullName { get; set; } = "";
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public int LoyaltyPoints { get; set; }
    public bool IsActive { get; set; }
    public string? CustomerCode { get; set; }
    public DateTime? Birthdate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
