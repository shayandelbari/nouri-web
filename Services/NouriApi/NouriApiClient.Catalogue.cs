using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>Food categories and food tags: /api/food-categories, /api/food-tags.</summary>
public sealed partial class NouriApiClient
{
    // ---------- Food categories (admin) ----------

    /// <summary>Admin: every food category, including the deactivated ones.</summary>
    public async Task<IReadOnlyList<FoodCategoryResponse>> GetAllFoodCategoriesAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/food-categories/all", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<FoodCategoryResponse>>(Json, ct))!;
    }

    /// <summary>Admin: 409 if another category already has this name.</summary>
    public async Task<FoodCategoryResponse> CreateFoodCategoryAsync(string name, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/food-categories", new FoodCategoryRequest(name), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FoodCategoryResponse>(Json, ct))!;
    }

    /// <summary>Admin: 409 if another category already has this name.</summary>
    public async Task<FoodCategoryResponse> RenameFoodCategoryAsync(string id, string name, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync(
            $"api/food-categories/{Uri.EscapeDataString(id)}", new FoodCategoryRequest(name), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FoodCategoryResponse>(Json, ct))!;
    }

    /// <summary>Admin: deactivating hides it from restaurants. 409 if a food item still uses it.</summary>
    public async Task<FoodCategoryResponse> SetFoodCategoryActiveAsync(string id, bool active, CancellationToken ct = default)
    {
        var action = active ? "activate" : "deactivate";
        using var response = await http.PatchAsync($"api/food-categories/{Uri.EscapeDataString(id)}/{action}", null, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FoodCategoryResponse>(Json, ct))!;
    }

    // ---------- Food tags (admin) ----------

    /// <summary>Admin: every food tag, including the deactivated ones.</summary>
    public async Task<IReadOnlyList<FoodTagResponse>> GetAllFoodTagsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/food-tags/all", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<FoodTagResponse>>(Json, ct))!;
    }

    /// <summary>Admin: 409 if another tag already has this name.</summary>
    public async Task<FoodTagResponse> CreateFoodTagAsync(string name, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/food-tags", new FoodTagRequest(name), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FoodTagResponse>(Json, ct))!;
    }

    /// <summary>Admin: 409 if another tag already has this name.</summary>
    public async Task<FoodTagResponse> RenameFoodTagAsync(string id, string name, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync(
            $"api/food-tags/{Uri.EscapeDataString(id)}", new FoodTagRequest(name), Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FoodTagResponse>(Json, ct))!;
    }

    /// <summary>Admin: deactivating hides it from restaurants. 409 if a food item still uses it.</summary>
    public async Task<FoodTagResponse> SetFoodTagActiveAsync(string id, bool active, CancellationToken ct = default)
    {
        var action = active ? "activate" : "deactivate";
        using var response = await http.PatchAsync($"api/food-tags/{Uri.EscapeDataString(id)}/{action}", null, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FoodTagResponse>(Json, ct))!;
    }
}
