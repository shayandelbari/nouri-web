using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Admin.Models;

/// <summary>/Admin/Restaurants: the restaurants in one status (a tab), and how many there are in each.</summary>
public sealed class RestaurantListViewModel
{
    /// <summary>The tab that's open. Pending by default: that's the queue waiting for a decision.</summary>
    public RestaurantStatus Status { get; init; }

    /// <summary>The restaurants in Status, by name.</summary>
    public IReadOnlyList<RestaurantResponse> Restaurants { get; init; } = [];

    /// <summary>The number on each tab. Empty if the API couldn't be reached.</summary>
    public IReadOnlyDictionary<RestaurantStatus, int> Counts { get; init; } = new Dictionary<RestaurantStatus, int>();

    /// <summary>Category id to name. A category that couldn't be loaded shows as its id.</summary>
    public IReadOnlyDictionary<string, string> CategoryNames { get; init; } = new Dictionary<string, string>();

    /// <summary>The category's name. Profiles created outside the web onboarding can be missing one.</summary>
    public string CategoryName(string? id) => id is null ? "No category" : CategoryNames.GetValueOrDefault(id, id);

    /// <summary>The restaurant's name, or a placeholder for a profile saved without one.</summary>
    public static string NameOf(RestaurantResponse restaurant) =>
        string.IsNullOrWhiteSpace(restaurant.Name) ? "Unnamed restaurant" : restaurant.Name;
}
