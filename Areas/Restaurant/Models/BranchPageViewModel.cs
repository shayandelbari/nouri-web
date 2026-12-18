using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>A branch's page: the branch, its orders to hand over and its postings. A list is null if it couldn't be loaded.
/// Postings are only loaded for their own tab. Orders always are, because their tab shows how many are waiting.</summary>
public sealed record BranchPageViewModel(
    BranchResponse Branch,
    BranchTab Tab,
    IReadOnlyList<OrderResponse>? WaitingOrders,
    IReadOnlyList<PostingCardViewModel>? Postings);
