namespace Nouri.Web.Models.Api;

/// <summary>A category for food items, like Desserts. Restaurants pick from the active ones. Mirrors FoodCategoryResponse.java.</summary>
public sealed record FoodCategoryResponse(string Id, string Name, bool Active);
