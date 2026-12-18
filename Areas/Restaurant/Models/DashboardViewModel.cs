using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>The dashboard: the restaurant, its active postings and its branches. A list is null if it couldn't be loaded.</summary>
public sealed record DashboardViewModel(
    RestaurantResponse Restaurant,
    IReadOnlyList<PostingCardViewModel>? ActivePostings,
    IReadOnlyList<BranchResponse>? Branches);
