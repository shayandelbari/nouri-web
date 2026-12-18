namespace Nouri.Web.Models.Api;

/// <summary>A category a restaurant can pick, like Bakery. Mirrors RestaurantCategoryResponse.java.</summary>
public sealed record RestaurantCategoryResponse(string Id, string Name, bool Active);
