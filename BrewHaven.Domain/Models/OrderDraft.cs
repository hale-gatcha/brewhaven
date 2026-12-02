namespace BrewHaven.Domain.Models;

/// <summary>
/// The cart from Place Order, handed to the payment pop-up. Nothing is in the database until the payment
/// succeeds; the order, items, payment, stock and points are then saved together.
/// </summary>
public sealed class OrderDraft
{
    public int BranchId { get; init; }
    public string BranchName { get; init; } = "";
    public int? CustomerId { get; init; }
    public string CustomerName { get; init; } = "Walk-in guest";
    public int CustomerPoints { get; init; }
    public string OrderType { get; init; } = "Dine-In";   // "Dine-In" or "Takeout"
    public int? TableNumber { get; init; }
    public int? PromotionId { get; init; }                  // promo picked on the Place Order page (can be changed at payment)
    public List<OrderDraftLine> Lines { get; init; } = [];
    public decimal Subtotal => Lines.Sum(l => l.LineTotal);
}
