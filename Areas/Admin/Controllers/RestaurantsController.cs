using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>
/// /Admin/Restaurants: every restaurant, one tab per status. Pending is the approval queue.
/// What an admin can do depends on the status, like in RestaurantService.java:
///   Pending   -> Approve, or Reject with a reason (the owner can fix the profile and resubmit)
///   Approved  -> Suspend with a reason (the API also cancels its postings on sale)
///   Suspended -> Reinstate (the API's approve)
/// Every action redirects back to the tab it came from, with a toast.
/// </summary>
public sealed class RestaurantsController(NouriApiClient api, ILogger<RestaurantsController> logger)
    : AdminControllerBase(logger)
{
    [HttpGet]
    public async Task<IActionResult> Index(RestaurantStatus status = RestaurantStatus.Pending, CancellationToken ct = default)
    {
        IReadOnlyList<RestaurantResponse> all;
        try
        {
            all = await api.GetAllRestaurantsAsync(ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading restaurants");
            return View(new RestaurantListViewModel { Status = status });
        }

        return View(new RestaurantListViewModel
        {
            Status = status,
            Restaurants = all
                .Where(r => r.Status == status)
                .OrderBy(r => r.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList(),
            Counts = all.GroupBy(r => r.Status).ToDictionary(g => g.Key, g => g.Count()),
            CategoryNames = await LoadCategoryNamesAsync(ct)
        });
    }

    /// <summary>Pending -> Approved, or Suspended -> Approved (reinstate). status is the tab to go back to.</summary>
    [HttpPost]
    public async Task<IActionResult> Approve(string id, RestaurantStatus status, CancellationToken ct)
    {
        try
        {
            var saved = await api.ApproveRestaurantAsync(id, ct);
            TempData.AddToast(ToastVariant.Success, $"{RestaurantListViewModel.NameOf(saved)} can sell on Nouri.",
                title: status == RestaurantStatus.Suspended ? "Restaurant reinstated" : "Restaurant approved");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "approving a restaurant");
        }

        return BackTo(status);
    }

    [HttpPost]
    public async Task<IActionResult> Reject(string id, StatusReasonViewModel model, RestaurantStatus status, CancellationToken ct)
    {
        if (ToastIfInvalid())
        {
            return BackTo(status);
        }

        try
        {
            var saved = await api.RejectRestaurantAsync(id, model.Reason.Trim(), ct);
            TempData.AddToast(ToastVariant.Success, $"{RestaurantListViewModel.NameOf(saved)} can fix its profile and send it again.",
                title: "Restaurant rejected");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "rejecting a restaurant");
        }

        return BackTo(status);
    }

    /// <summary>returnUrl is set when another page sent the form, like a flagged restaurant on /Admin/Reports.</summary>
    [HttpPost]
    public async Task<IActionResult> Suspend(
        string id, StatusReasonViewModel model, RestaurantStatus status, string? returnUrl, CancellationToken ct)
    {
        if (ToastIfInvalid())
        {
            return BackTo(status, returnUrl);
        }

        try
        {
            var saved = await api.SuspendRestaurantAsync(id, model.Reason.Trim(), ct);
            TempData.AddToast(ToastVariant.Success, $"{RestaurantListViewModel.NameOf(saved)}'s postings on sale were cancelled and its open reports resolved.",
                title: "Restaurant suspended");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "suspending a restaurant");
        }

        return BackTo(status, returnUrl);
    }

    // ---------- Helpers ----------

    /// <summary>Back to the tab the admin came from, or to returnUrl when it's a page of this site.</summary>
    private IActionResult BackTo(RestaurantStatus status, string? returnUrl = null) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index), new { status });

    /// <summary>For the category column. Includes deactivated categories, which restaurants may still have.</summary>
    private async Task<IReadOnlyDictionary<string, string>> LoadCategoryNamesAsync(CancellationToken ct)
    {
        try
        {
            var categories = await api.GetAllRestaurantCategoriesAsync(ct);
            return categories.ToDictionary(c => c.Id, c => c.Name);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            // Not worth failing the page for: the toast says so, and the ids show instead.
            AddError(ex, "loading categories");
            return new Dictionary<string, string>();
        }
    }
}
