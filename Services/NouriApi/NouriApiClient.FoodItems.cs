using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>The signed-in restaurant's food items (/api/food-items), and the categories and tags they can have.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>All of them, including archived ones.</summary>
    public async Task<IReadOnlyList<FoodItemResponse>> GetMyFoodItemsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/food-items", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<FoodItemResponse>>(Json, ct))!;
    }

    /// <summary>Creates a food item. The API answers 409 if the category or a tag was just deactivated.</summary>
    public async Task<FoodItemResponse> CreateFoodItemAsync(FoodItemRequest body, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/food-items", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<FoodItemResponse>(Json, ct))!;
    }

    /// <summary>The active categories.</summary>
    public async Task<IReadOnlyList<FoodCategoryResponse>> GetFoodCategoriesAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/food-categories", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<FoodCategoryResponse>>(Json, ct))!;
    }

    /// <summary>The active tags.</summary>
    public async Task<IReadOnlyList<FoodTagResponse>> GetFoodTagsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/food-tags", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<FoodTagResponse>>(Json, ct))!;
    }
}
