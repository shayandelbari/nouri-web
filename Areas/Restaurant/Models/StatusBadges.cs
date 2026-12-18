using Nouri.Web.Models.Api;
using Nouri.Web.Models.Dashboard;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>How each status reads, in one place, so it's the same on every page: branch.Status.ToBadge().</summary>
public static class StatusBadges
{
    public static Badge ToBadge(this RestaurantStatus status) => status switch
    {
        RestaurantStatus.Approved => new Badge("Approved", BadgeTone.Positive),
        RestaurantStatus.Rejected => new Badge("Not approved", BadgeTone.Negative),
        RestaurantStatus.Suspended => new Badge("Suspended", BadgeTone.Negative),
        _ => new Badge("Pending approval", BadgeTone.Neutral)
    };

    public static Badge ToBadge(this BranchStatus status) => status switch
    {
        BranchStatus.Open => new Badge("Open", BadgeTone.Positive),
        BranchStatus.TemporarilyClosed => new Badge("Paused", BadgeTone.Warning),
        _ => new Badge("Closed", BadgeTone.Neutral)
    };

    public static Badge ToBadge(this OrderStatus status) => status switch
    {
        OrderStatus.Paid => new Badge("Waiting for pickup", BadgeTone.Warning),
        OrderStatus.PickedUp => new Badge("Picked up", BadgeTone.Positive),
        OrderStatus.Cancelled => new Badge("Cancelled", BadgeTone.Negative),
        OrderStatus.Refunded => new Badge("Refunded", BadgeTone.Negative),
        OrderStatus.NoShow => new Badge("Not picked up", BadgeTone.Neutral),
        _ => new Badge("Not paid", BadgeTone.Neutral)
    };
}
