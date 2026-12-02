namespace BrewHaven.WinForms.Services;

/// <summary>App-level database concerns the screens need, on top of <see cref="DbHelper"/>.</summary>
public static class DatabaseService
{
    /// <summary>Adds any missing columns/tables the pages rely on (once per run; harmless if already done).</summary>
    public static void EnsureSchema() => DbHelper.EnsureSchema();

    /// <summary>The signed-in shop's name, for window titles.</summary>
    public static string? CurrentShopName => DbHelper.CurrentTenant?.ShopName;
}
