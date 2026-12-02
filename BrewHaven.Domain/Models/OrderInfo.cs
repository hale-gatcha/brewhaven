using System.Data;

namespace BrewHaven.Domain.Models;

/// <summary>Everything about one order: header, items and (if paid) the payment. Used by details, payment and receipt.</summary>
public sealed class OrderInfo
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = "";
    public string? BranchAddress { get; set; }
    public string? BranchContact { get; set; }
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = "Walk-in guest";
    public string? CustomerCode { get; set; }
    public int CustomerPoints { get; set; }
    public string StaffName { get; set; } = "";
    public string OrderType { get; set; } = "";
    public int? TableNumber { get; set; }
    public string Status { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public int PointsEarned { get; set; }
    public int? PromotionId { get; set; }
    public string? PromotionName { get; set; }
    /// <summary>Columns: MenuItemId, Item, Size, Qty, Unit Price, Line Total.</summary>
    public DataTable Items { get; set; } = new();
    public PaymentInfo? Payment { get; set; }
    public string? RedemptionNote { get; set; }
}
