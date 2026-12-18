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

    // ---------- Admin ----------

    /// <summary>Admin: every restaurant, in every status.</summary>
    public async Task<IReadOnlyList<RestaurantResponse>> GetAllRestaurantsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/restaurants/all", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<RestaurantResponse>>(Json, ct))!;
    }

    /// <summary>Admin: Pending or Suspended becomes Approved. 409 from any other status.</summary>
    public async Task<RestaurantResponse> ApproveRestaurantAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.PatchAsync($"api/restaurants/{Uri.EscapeDataString(id)}/approve", null, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantResponse>(Json, ct))!;
    }

    /// <summary>Admin: Pending becomes Rejected. The owner sees the reason and can fix the profile and resubmit.</summary>
    public async Task<RestaurantResponse> RejectRestaurantAsync(string id, string reason, CancellationToken ct = default)
    {
        using var response = await http.PatchAsJsonAsync(
            $"api/restaurants/{Uri.EscapeDataString(id)}/reject", new RestaurantStatusRequest(reason), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantResponse>(Json, ct))!;
    }

    /// <summary>Admin: Approved becomes Suspended. The API also cancels the restaurant's postings that are on sale.</summary>
    public async Task<RestaurantResponse> SuspendRestaurantAsync(string id, string reason, CancellationToken ct = default)
    {
        using var response = await http.PatchAsJsonAsync(
            $"api/restaurants/{Uri.EscapeDataString(id)}/suspend", new RestaurantStatusRequest(reason), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantResponse>(Json, ct))!;
    }

    /// <summary>Admin: every restaurant category, including the deactivated ones.</summary>
    public async Task<IReadOnlyList<RestaurantCategoryResponse>> GetAllRestaurantCategoriesAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/restaurant-categories/all", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<RestaurantCategoryResponse>>(Json, ct))!;
    }

    /// <summary>Admin: 409 if another category already has this name.</summary>
    public async Task<RestaurantCategoryResponse> CreateRestaurantCategoryAsync(string name, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/restaurant-categories", new RestaurantCategoryRequest(name), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantCategoryResponse>(Json, ct))!;
    }

    /// <summary>Admin: 409 if another category already has this name.</summary>
    public async Task<RestaurantCategoryResponse> RenameRestaurantCategoryAsync(string id, string name, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync(
            $"api/restaurant-categories/{Uri.EscapeDataString(id)}", new RestaurantCategoryRequest(name), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantCategoryResponse>(Json, ct))!;
    }

    /// <summary>Admin: deactivating hides it from onboarding. 409 if a restaurant still uses it.</summary>
    public async Task<RestaurantCategoryResponse> SetRestaurantCategoryActiveAsync(string id, bool active, CancellationToken ct = default)
    {
        var action = active ? "activate" : "deactivate";
        using var response = await http.PatchAsync($"api/restaurant-categories/{Uri.EscapeDataString(id)}/{action}", null, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<RestaurantCategoryResponse>(Json, ct))!;
    }

    // ---------- Categories ----------

    /// <summary>The categories a restaurant can pick from (active ones only).</summary>
    public async Task<IReadOnlyList<RestaurantCategoryResponse>> GetRestaurantCategoriesAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/restaurant-categories", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<RestaurantCategoryResponse>>(Json, ct))!;
    }
}
