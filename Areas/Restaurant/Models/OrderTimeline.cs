using Nouri.Web.Infrastructure;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>One step of an order. Detail is the time, or an explanation. Done is false for a step that's still to come.</summary>
public sealed record OrderStep(string Title, string? Detail = null, bool Done = true);

public static class OrderTimeline
{
    /// <summary>What happened to an order so far, oldest first, and what it's waiting for.</summary>
    public static IEnumerable<OrderStep> Timeline(this OrderResponse order)
    {
        if (order.PaidAt is { } paid)
        {
            yield return new OrderStep("Paid", MontrealTime.Date(paid));
        }

        if (order.PickedUpAt is { } pickedUp)
        {
            yield return new OrderStep("Picked up", MontrealTime.Date(pickedUp));
        }

        if (order.CancelledAt is { } cancelled)
        {
            yield return new OrderStep("Cancelled", MontrealTime.Date(cancelled));
        }

        if (order.RefundedAmount > 0)
        {
            yield return new OrderStep("Refunded", Money.Format(order.RefundedAmount));
        }
        else if (order is { Status: OrderStatus.Cancelled, PaidAt: not null })
        {
            // Stripe didn't answer. The backend tries again every minute.
            yield return new OrderStep("Refund in progress", Done: false);
        }

        if (order.Status == OrderStatus.Paid)
        {
            yield return new OrderStep("Waiting for the customer", Done: false);
        }
        else if (order.Status == OrderStatus.NoShow)
        {
            yield return new OrderStep("Not picked up", "The customer didn't come in time. No-shows aren't refunded.");
        }
    }
}
