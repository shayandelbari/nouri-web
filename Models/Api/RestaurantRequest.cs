namespace Nouri.Web.Models.Api;

/// <summary>
/// Body of POST and PUT /api/restaurants/me. LogoPath is the ImagePath returned by POST /api/images.
/// Mirrors RestaurantRequest.java.
/// </summary>
public sealed record RestaurantRequest(string Name, string? Phone, string LogoPath, string CategoryId);
