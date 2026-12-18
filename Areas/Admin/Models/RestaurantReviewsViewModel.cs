using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Admin.Models;

/// <summary>/Admin/Reviews/Index/{restaurantId}: one restaurant's reviews, hidden ones included, newest first.</summary>
public sealed record RestaurantReviewsViewModel(RestaurantResponse Restaurant, IReadOnlyList<ReviewResponse> Reviews)
{
    /// <summary>The reviews clients and the restaurant can see.</summary>
    public int VisibleCount => Reviews.Count(r => r.Status == ReviewStatus.Visible);

    public int HiddenCount => Reviews.Count - VisibleCount;

    /// <summary>The average clients see (visible reviews only), rounded to one decimal. Null when there are none.</summary>
    public double? Average => VisibleCount == 0
        ? null
        : Math.Round(Reviews.Where(r => r.Status == ReviewStatus.Visible).Average(r => r.Score), 1);
}
