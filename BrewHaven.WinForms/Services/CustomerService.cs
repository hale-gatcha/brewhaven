using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Customer Registration, Record Customer Information and View Customer History, on top of <see cref="CustomerRepository"/>.</summary>
public sealed class CustomerService
{
    private readonly CustomerRepository repository = new();

    public DataTable GetList() => repository.GetList();
    public DataTable GetRecent() => repository.GetRecent();
    public DataTable GetPickerList() => repository.GetPickerList();
    public Customer? Get(int customerId) => repository.GetById(customerId);
    public List<CustomerConflict> FindConflicts(string contact, string? email, int excludeId) => repository.FindConflicts(contact, email, excludeId);

    /// <summary>Shared rules for Customer Registration and Record Customer Information. Returns an error message, or null when valid.</summary>
    public static string? ValidateBasic(string name, string contact, string email)
    {
        if (name.Length == 0) return "Full name is required.";
        if (contact.Length == 0) return "Contact number is required.";
        if (!Validation.IsValidPhMobile(contact)) return "Contact number must be an 11-digit PH mobile number starting with 09 (e.g. 09171234567).";
        if (email.Length > 0 && !Validation.IsValidEmail(email)) return "Enter a valid email address (e.g. name@example.com), or leave it blank.";
        return null;
    }

    /// <summary>Registers a customer (CustomerId 0, returns the new id) or updates one (returns its id, or 0 when it no longer exists).</summary>
    public int Save(Customer customer)
    {
        if (customer.CustomerId == 0) return repository.Insert(customer);
        return repository.Update(customer) ? customer.CustomerId : 0;
    }

    public bool UpdateBasic(int customerId, string name, string contact, string? email) => repository.UpdateBasic(customerId, name, contact, email);
    /// <summary>Archives a customer (their history stays). Returns false when they were already archived or no longer exist.</summary>
    public bool Archive(int customerId, string? reason)
    {
        string? name = repository.GetById(customerId)?.FullName;
        bool archived = repository.Archive(customerId, reason);
        if (archived)
            ActivityLogger.Log(ActivityLogger.Archived(ArchiveRules.Customer),
                $"Customer archived: {name ?? "#" + customerId}{BranchService.ReasonSuffix(reason)}", Session.CurrentUser?.BranchId);
        return archived;
    }

    /// <summary>The text block shown on View Customer History: favorites, usual order type, notes, points and contact.</summary>
    public string DescribePreferences(Customer c)
    {
        DataTable favorites = repository.GetFavoriteItems(c.CustomerId);
        var saved = repository.GetSavedPreference(c.CustomerId);
        string? usualType = repository.GetUsualOrderType(c.CustomerId);

        string favs = favorites.Rows.Count > 0
            ? string.Join(", ", favorites.Rows.Cast<DataRow>().Select(r => $"{r["ItemName"]} ({r["Qty"]})"))
            : saved?.ItemName is string pref ? pref + " (saved preference)" : "No orders yet";
        string type = usualType ?? saved?.OrderType ?? "-";
        var notes = new[] { c.Notes, saved?.Notes }.Where(n => !string.IsNullOrWhiteSpace(n));
        return $"Favorite items:  {favs}\n" +
               $"Usual order type:  {type}\n" +
               $"Notes:  {(notes.Any() ? string.Join("; ", notes) : "-")}\n" +
               $"Loyalty points balance:  {c.LoyaltyPoints:N0}\n" +
               $"Contact:  {c.ContactNumber}{(string.IsNullOrEmpty(c.Email) ? "" : "  ·  " + c.Email)}";
    }

    public DataTable GetOrderHistory(int customerId) => repository.GetOrderHistory(customerId);
}
