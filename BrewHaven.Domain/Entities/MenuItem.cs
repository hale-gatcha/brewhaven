namespace BrewHaven.Domain.Entities;

/// <summary>A drink or food item on the menu. Table: MenuItems.</summary>
public sealed class MenuItem
{
    public int MenuItemId { get; set; }
    public string ItemName { get; set; } = "";
    public string Category { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
}
