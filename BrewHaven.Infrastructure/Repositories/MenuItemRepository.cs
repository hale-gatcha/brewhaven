using System.Data;
using static BrewHaven.Infrastructure.Data.DbHelper;

namespace BrewHaven.Infrastructure.Repositories;

/// <summary>Menu items (drinks and food).</summary>
public sealed class MenuItemRepository
{
    /// <summary>Id / "Name (Category)" pairs for dropdowns.</summary>
    public DataTable GetLookup() =>
        Query("SELECT MenuItemId, ItemName + ' (' + Category + ')' AS Name FROM MenuItems ORDER BY ItemName");

    /// <summary>All menu items as entities.</summary>
    public List<MenuItem> GetAll() => Query("SELECT MenuItemId, ItemName, Category, Description, Price, IsAvailable FROM MenuItems ORDER BY Category, ItemName")
        .Rows.Cast<DataRow>()
        .Select(r => new MenuItem
        {
            MenuItemId = (int)r["MenuItemId"], ItemName = (string)r["ItemName"], Category = (string)r["Category"],
            Description = r["Description"] as string, Price = (decimal)r["Price"], IsAvailable = (bool)r["IsAvailable"],
        })
        .ToList();

    /// <summary>Distinct categories used by menu items and inventory (for auto-complete).</summary>
    public List<string> GetAllCategories() =>
        Query("SELECT DISTINCT Category FROM Inventory WHERE IsArchived = 0 UNION SELECT DISTINCT Category FROM MenuItems").Rows.Cast<DataRow>()
            .Select(r => (string)r[0]).ToList();
}
