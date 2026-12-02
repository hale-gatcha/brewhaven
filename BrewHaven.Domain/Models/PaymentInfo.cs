namespace BrewHaven.Domain.Models;

/// <summary>The payment recorded for an order.</summary>
public sealed class PaymentInfo
{
    public string Method { get; set; } = "";
    public decimal AmountPaid { get; set; }
    public decimal ChangeAmount { get; set; }
    public string? CardType { get; set; }
    public string? CardLast4 { get; set; }
    public string? Provider { get; set; }
    public string? ReferenceNumber { get; set; }
    public DateTime PaidAt { get; set; }
    public string? ReceivedBy { get; set; }
}
