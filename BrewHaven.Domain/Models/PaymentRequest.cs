namespace BrewHaven.Domain.Models;

/// <summary>What the cashier entered on the payment pop-up (method details, promo and reward chosen).</summary>
public sealed class PaymentRequest
{
    public string Method { get; init; } = "Cash";      // Cash, Card or E-Wallet
    public decimal AmountTendered { get; init; }        // Cash only
    public string? CardType { get; init; }
    public string? CardLast4 { get; init; }
    public string? ApprovalReference { get; init; }     // Card
    public string? Provider { get; init; }              // E-Wallet: GCash / Maya
    public string? WalletReference { get; init; }       // E-Wallet
    public int? PromotionId { get; init; }
    public int? RewardId { get; init; }
}
