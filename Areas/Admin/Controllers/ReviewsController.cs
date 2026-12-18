using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>
/// /Admin/Reviews/Index/{restaurantId}: what clients wrote about one restaurant. Opened from /Admin/Restaurants.
/// The admin sees every review, hidden ones included, and can hide one (abusive, off-topic...) or show it again.
/// Hidden means hidden from clients and the restaurant, not from admins.
/// </summary>
public sealed class ReviewsController(NouriApiClient api, ILogger<ReviewsController> logger) : AdminControllerBase(logger)
{
    [HttpGet]
    public async Task<IActionResult> Index(string id, CancellationToken ct)
    {
        try
        {
            // There's no admin endpoint for one restaurant in any status, so it's found in the full list.
            var restaurant = (await api.GetAllRestaurantsAsync(ct)).FirstOrDefault(r => r.Id == id);
            if (restaurant is null)
            {
                TempData.AddToast(ToastVariant.Error, "That restaurant doesn't exist anymore.");
                return RedirectToAction("Index", "Restaurants");
            }

            var reviews = await api.GetAllRestaurantReviewsAsync(id, ct);
            return View(new RestaurantReviewsViewModel(
                restaurant,
                reviews.OrderByDescending(r => r.CreatedAt).ToList()));
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "loading reviews");
            return RedirectToAction("Index", "Restaurants");
        }
    }

    /// <summary>id is the review; restaurantId is the page to go back to.</summary>
    [HttpPost]
    public async Task<IActionResult> Hide(string id, string restaurantId, CancellationToken ct)
    {
        try
        {
            await api.SetReviewVisibleAsync(id, visible: false, ct);
            TempData.AddToast(ToastVariant.Success, "Clients and the restaurant don't see it anymore.", title: "Review hidden");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "hiding a review");
        }

        return RedirectToAction(nameof(Index), new { id = restaurantId });
    }

    [HttpPost]
    public async Task<IActionResult> Show(string id, string restaurantId, CancellationToken ct)
    {
        try
        {
            await api.SetReviewVisibleAsync(id, visible: true, ct);
            TempData.AddToast(ToastVariant.Success, "Clients and the restaurant can see it again.", title: "Review shown");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "showing a review");
        }

        return RedirectToAction(nameof(Index), new { id = restaurantId });
    }
}
