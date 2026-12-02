namespace BrewHaven.Infrastructure.Security;

/// <summary>
/// The signed-in user. Desktop app: set once at login (app-wide). API: set per request with <see cref="BeginScope"/>.
/// Repositories read it to enforce role rules.
/// </summary>
public static class Session
{
    private static UserAccount? appUser;
    private static readonly AsyncLocal<UserAccount?> scopedUser = new();

    public static UserAccount? CurrentUser
    {
        get => scopedUser.Value ?? appUser;
        set => appUser = value;
    }

    /// <summary>API: uses <paramref name="user"/> for the current request only (dispose the result to end it).</summary>
    public static IDisposable BeginScope(UserAccount user)
    {
        UserAccount? previous = scopedUser.Value;
        scopedUser.Value = user;
        return new Scope(() => scopedUser.Value = previous);
    }

    private sealed class Scope(Action onDispose) : IDisposable
    {
        public void Dispose() => onDispose();
    }
}
