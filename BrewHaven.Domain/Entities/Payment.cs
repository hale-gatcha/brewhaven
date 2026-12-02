namespace BrewHaven.Domain.Entities;

/// <summary>A payment for an order (cash, card or e-wallet). Table: Payments.</summary>
public sealed class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public string Method { get; set; } = "";
    public decimal AmountPaid { get; set; }
    public decimal ChangeAmount { get; set; }
    public DateTime PaidAt { get; set; }
    public string? CardType { get; set; }
    public string? CardLast4 { get; set; }
    public string? Provider { get; set; }
    public string? ReferenceNumber { get; set; }
    public int? ReceivedByUserId { get; set; }
}
