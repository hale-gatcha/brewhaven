namespace BrewHaven.Domain.Entities;

/// <summary>One line of an order. Table: OrderItems.</summary>
public sealed class OrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int MenuItemId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? LineTotal { get; set; }
    public string? Size { get; set; }
}
