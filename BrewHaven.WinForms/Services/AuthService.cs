namespace BrewHaven.WinForms.Services;

/// <summary>Log in: pick a shop (tenant) from MasterCRM, then check the username and password in that shop's database.</summary>
public sealed class AuthService
{
    private readonly TenantRepository tenants = new();
    private readonly UserRepository users = new();

    /// <summary>Active, not archived shops for the login screen.</summary>
    public List<Tenant> GetShops() => tenants.GetActiveTenants();

    /// <summary>The name of an archived shop, for the login screen's message when no active shop is left (or null).</summary>
    public string? GetArchivedShopName() => tenants.GetArchivedShopName();

    /// <summary>
    /// Switches to <paramref name="shop"/>'s database and checks the credentials. On success the account becomes
    /// <see cref="Session.CurrentUser"/> and is returned; returns null for a wrong username or password.
    /// Throws <see cref="LoginBlockedException"/> (message for the user) when the password is right but the account or the
    /// shop is archived. The archive status is only revealed after the password has been verified.
    /// </summary>
    public UserAccount? Login(Tenant shop, string username, string password)
    {
        DbHelper.UseTenant(shop);
        DbHelper.EnsureSchema();   // the archive columns must exist before the login query reads them
        var check = users.GetLoginCheck(username);
        if (check is not { } found || !PasswordHasher.Verify(password, found.Hash)) return null;
        if (tenants.IsArchived(shop.TenantId))
            throw new LoginBlockedException($"The shop \"{shop.ShopName}\" has been archived, so none of its accounts can log in.\nContact the system administrator.");
        if (found.Archived)
            throw new LoginBlockedException("This account has been archived.\nAsk an Admin to restore it from the Archive page.");
        UserAccount account = users.Authenticate(username) ?? throw new InvalidOperationException("Unable to load the authenticated account.");
        Session.CurrentUser = account;
        ActivityLogger.LogLogin(account);   // only when ActivityLogger.LogLogins is true
        return account;
    }

    public static void Logout() => Session.CurrentUser = null;
}
