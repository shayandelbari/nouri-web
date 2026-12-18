using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>A branch's order history, newest first.</summary>
public sealed record OrderHistoryViewModel(BranchResponse Branch, IReadOnlyList<OrderResponse> Orders);

/// <summary>The pickup code form (_PickupForm). FromBranch: it's on the branch's page, so a wrong code returns there.</summary>
public sealed record PickupFormViewModel(OrderResponse Order, bool FromBranch);

public static class OrderExtensions
{
    /// <summary>The orders to hand over, the ones whose pickup ends soonest first.</summary>
    public static IReadOnlyList<OrderResponse> WaitingForPickup(this IEnumerable<OrderResponse> orders) =>
        orders.Where(order => order.Status == OrderStatus.Paid).OrderBy(order => order.PickupEnd).ToList();
}
