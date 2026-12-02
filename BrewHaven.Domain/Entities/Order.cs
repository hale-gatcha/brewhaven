namespace BrewHaven.Domain.Entities;

/// <summary>A customer order taken by Staff. Table: Orders.</summary>
public sealed class Order
{
    public int OrderId { get; set; }
    public int BranchId { get; set; }
    public int? CustomerId { get; set; }
    public int StaffUserId { get; set; }
    public string OrderType { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public int PointsEarned { get; set; }
    public DateTime OrderDate { get; set; }
    public int? TableNumber { get; set; }
    public int? PromotionId { get; set; }
}
