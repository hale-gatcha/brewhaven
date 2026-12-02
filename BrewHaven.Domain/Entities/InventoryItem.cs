namespace BrewHaven.Domain.Entities;

/// <summary>A stock item of a branch. Table: Inventory.</summary>
public sealed class InventoryItem
{
    public int InventoryId { get; set; }
    public int BranchId { get; set; }
    public int? MenuItemId { get; set; }
    public string ItemName { get; set; } = "";
    public string Category { get; set; } = "";
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? Unit { get; set; }
    public decimal? UnitCost { get; set; }
    public string? Supplier { get; set; }
}
