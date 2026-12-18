namespace Nouri.Web.Models.Api;

/// <summary>The code the customer shows at pickup. Mirrors PickupRequest.java.</summary>
public sealed record PickupRequest(string PickupCode);

/// <summary>Why the restaurant cancels an order. The customer sees it. Mirrors CancelRequest.java.</summary>
public sealed record CancelOrderRequest(string Reason);
