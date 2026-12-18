namespace Nouri.Web.Models.Api;

/// <summary>A tag for food items, like Vegan. Restaurants pick from the active ones. Mirrors FoodTagResponse.java.</summary>
public sealed record FoodTagResponse(string Id, string Name, bool Active);
