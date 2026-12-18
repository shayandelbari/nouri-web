namespace Nouri.Web.Models.Api;

/// <summary>
/// Body of PATCH /api/restaurants/{id}/reject and /suspend. The owner sees Reason as the restaurant's StatusReason.
/// Mirrors RestaurantStatusRequest.java.
/// </summary>
public sealed record RestaurantStatusRequest(string Reason);
