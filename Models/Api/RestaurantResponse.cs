namespace Nouri.Web.Models.Api;

/// <summary>A restaurant's profile. StatusReason explains a rejection or suspension. Mirrors RestaurantResponse.java.</summary>
public sealed record RestaurantResponse(
    string Id,
    string Name,
    string? Phone,
    ImageResponse? Logo,
    string CategoryId,
    RestaurantStatus Status,
    string? StatusReason);

/// <summary>An uploaded image. Url can be used directly in an img tag. Mirrors Image.java.</summary>
public sealed record ImageResponse(string StoragePath, string Url);

/// <summary>Mirrors Restaurant.RestaurantStatus in the backend. New restaurants start as Pending; admins decide the rest.</summary>
public enum RestaurantStatus
{
    Pending,
    Approved,
    Rejected,
    Suspended
}
