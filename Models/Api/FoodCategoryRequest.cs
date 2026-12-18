namespace Nouri.Web.Models.Api;

/// <summary>Body of POST /api/food-categories (create) and PUT /api/food-categories/{id} (rename), admin only. Mirrors FoodCategoryRequest.java.</summary>
public sealed record FoodCategoryRequest(string Name);
