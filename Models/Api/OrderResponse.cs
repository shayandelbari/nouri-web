namespace Nouri.Web.Models.Api;

/// <summary>
/// A customer's order at one branch, with the prices at the time of buying. The parts of TransactionResponse.java that the
/// web shows (the backend calls an order a transaction). It has no pickup code: the customer has to say it.
/// </summary>
public sealed record OrderResponse(
    string Id,
    string BranchId,
    string? BranchName,
    IReadOnlyList<OrderItemResponse> Items,
    long Subtotal, // cents, like the other amounts
    long Gst,
    long Qst,
    long Total,
    OrderStatus Status,
    DateTimeOffset? PickupEnd,
    long RefundedAmount,
    DateTimeOffset? PaidAt, // null if it was never paid
    DateTimeOffset? PickedUpAt,
    DateTimeOffset? CancelledAt,
    string? CancellationReason);

public sealed record OrderItemResponse(string ItemName, long UnitPrice, int Quantity);

/// <summary>Mirrors Transaction.TransactionStatus in the backend.</summary>
public enum OrderStatus
{
    PendingPayment,
    Paid,
    PickedUp,
    Cancelled,
    Refunded,
    NoShow
}
