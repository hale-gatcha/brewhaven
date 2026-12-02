namespace BrewHaven.Domain.Entities;

/// <summary>A Stock In / Stock Out of an inventory item. Table: StockMovements.</summary>
public sealed class StockMovement
{
    public int MovementId { get; set; }
    public int InventoryId { get; set; }
    public string MovementType { get; set; } = "";
    public int Quantity { get; set; }
    public string Reason { get; set; } = "";
    public DateTime MovementDate { get; set; }
    public int? UserId { get; set; }
    public int? OrderId { get; set; }
    public DateTime CreatedAt { get; set; }
}
