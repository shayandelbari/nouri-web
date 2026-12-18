namespace Nouri.Web.Models.Api;

/// <summary>Body of POST /api/food-tags (create) and PUT /api/food-tags/{id} (rename), admin only. Mirrors FoodTagRequest.java.</summary>
public sealed record FoodTagRequest(string Name);
