using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>The dashboard: the restaurant and its branches. Branches is null if they couldn't be loaded.</summary>
public sealed record DashboardViewModel(RestaurantResponse Restaurant, IReadOnlyList<BranchResponse>? Branches);
