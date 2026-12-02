namespace BrewHaven.Domain.Models;

/// <summary>One cart line of an order that hasn't been saved yet.</summary>
public sealed record OrderDraftLine(int MenuItemId, string Name, string? Size, int Qty, decimal UnitPrice)
{
    public decimal LineTotal => UnitPrice * Qty;
}
