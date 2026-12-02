using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Browse Menu and Place Order, Payment and Order Details, on top of <see cref="OrderRepository"/>.</summary>
public sealed class OrderService
{
    private readonly OrderRepository orders = new();
    private readonly BranchRepository branches = new();
    private readonly CustomerRepository customers = new();

    public DataTable GetActiveBranches() => branches.GetLookup(activeOnly: true);
    public DataTable GetCustomerOptions() => orders.GetCustomerOptions();
    public Customer? GetCustomer(int customerId) => customers.GetById(customerId);
    public DataTable GetMenuWithStock(int branchId) => orders.GetMenuWithStock(branchId);
    public DataTable GetOrderPromos(int branchId) => orders.GetOrderPromos(branchId);
    public DataTable GetAffordableRewards(int points) => orders.GetAffordableRewards(points);
    public void CheckAvailability(int branchId, IEnumerable<OrderDraftLine> lines) => orders.CheckAvailability(branchId, lines);
    public OrderInfo? Load(int orderId) => orders.Load(orderId);

    /// <summary>Saves the paid order for the signed-in Staff user (see <see cref="OrderRepository.PlaceAndPay"/>).</summary>
    public (int OrderId, decimal Change) PlaceAndPay(OrderDraft draft, PaymentRequest payment) =>
        orders.PlaceAndPay(draft, payment, Session.CurrentUser?.UserId ?? 0);
}
