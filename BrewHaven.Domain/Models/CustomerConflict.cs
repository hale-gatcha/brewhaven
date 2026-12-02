namespace BrewHaven.Domain.Models;

/// <summary>An existing customer that already uses a contact number or email.</summary>
public sealed record CustomerConflict(int CustomerId, string FullName, string CustomerCode, bool SameContact, bool SameEmail);
