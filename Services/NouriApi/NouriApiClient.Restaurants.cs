using System.Net;
using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>Restaurant profiles and categories: /api/restaurants, /api/restaurant-categories.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>The signed-in restaurant's profile, or null if it hasn't done onboarding yet.</summary>
    public async Task<RestaurantResponse?> GetMyRestaurantAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/restaurants/me", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await ThrowIfFailedAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<RestaurantResponse>(Json, ct);
    }

    /// <summary>Creates the signed-in restaurant's profile, once. It starts as Pending.</summary>
    public async Task<RestaurantResponse> CreateMyRestaurantAsync(RestaurantRequest body, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/restaurants/me", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantResponse>(Json, ct))!;
    }

    /// <summary>Replaces the signed-in restaurant's profile. If it was Rejected, it goes back to Pending.</summary>
    public async Task<RestaurantResponse> UpdateMyRestaurantAsync(RestaurantRequest body, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync("api/restaurants/me", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantResponse>(Json, ct))!;
    }

    /// <summary>The categories a restaurant can pick from (active ones only).</summary>
    public async Task<IReadOnlyList<RestaurantCategoryResponse>> GetRestaurantCategoriesAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/restaurant-categories", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<RestaurantCategoryResponse>>(Json, ct))!;
    }
}
