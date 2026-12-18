using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>The dashboard: the restaurant, its orders to hand over, its active postings and its branches. A list is null if it couldn't be loaded.
/// Postings are only loaded for their own tab. Orders always are, because their tab shows how many are waiting.</summary>
public sealed record DashboardViewModel(
    RestaurantResponse Restaurant,
    DashboardTab Tab,
    IReadOnlyList<OrderResponse>? WaitingOrders,
    IReadOnlyList<PostingCardViewModel>? ActivePostings,
    IReadOnlyList<BranchResponse>? Branches);
