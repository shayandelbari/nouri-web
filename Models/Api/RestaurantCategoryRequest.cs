namespace Nouri.Web.Models.Api;

/// <summary>Body of POST /api/restaurant-categories (create) and PUT /api/restaurant-categories/{id} (rename), admin only. Mirrors RestaurantCategoryRequest.java.</summary>
public sealed record RestaurantCategoryRequest(string Name);
