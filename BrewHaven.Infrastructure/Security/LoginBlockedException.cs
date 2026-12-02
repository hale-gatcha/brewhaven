namespace BrewHaven.Infrastructure.Security;

/// <summary>
/// The username and password were right, but the account may not sign in: the account or its shop (tenant) is archived.
/// The message is meant to be shown to the user as-is.
/// </summary>
public sealed class LoginBlockedException(string message) : Exception(message);
