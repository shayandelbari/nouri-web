using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Restaurant.Services;

/// <summary>
/// The signed-in restaurant's profile and branches, for the length of one request. The controller, the view and the sidebar all
/// need it; keeping it here means GET /api/restaurants/me is called once per page instead of three times.
/// Registered as scoped in Program.cs (one instance per request). [RequireProfile] loads it.
/// </summary>
public sealed class CurrentRestaurant(NouriApiClient api)
{
    /// <summary>Null until it's loaded, if onboarding isn't done, or if the API failed.</summary>
    public RestaurantResponse? Profile { get; private set; }

    public async Task<RestaurantResponse?> LoadAsync(CancellationToken ct = default) =>
        Profile ??= await api.GetMyRestaurantAsync(ct);

    private Task<IReadOnlyList<BranchResponse>>? branches;

    /// <summary>
    /// All of the restaurant's branches. The sidebar shows them on every page and the dashboard needs them too.
    /// Keeping the Task, not only its result, means the second caller reuses the same API call even if it failed.
    /// </summary>
    public Task<IReadOnlyList<BranchResponse>> LoadBranchesAsync(CancellationToken ct = default) =>
        branches ??= api.GetMyBranchesAsync(ct);
}
