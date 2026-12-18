using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Restaurant.Filters;
using Nouri.Web.Areas.Restaurant.Models;
using Nouri.Web.Areas.Restaurant.Services;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>The restaurant's dashboard, /Restaurant: a card for each branch. The work happens inside a branch.</summary>
[RequireProfile]
public sealed class HomeController(CurrentRestaurant current, ILogger<HomeController> logger)
    : RestaurantControllerBase(logger)
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        IReadOnlyList<BranchResponse>? branches = null;
        try
        {
            branches = await current.LoadBranchesAsync(ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading branches");
        }

        return View(new DashboardViewModel(current.Profile!, branches)); // [RequireProfile] loaded the profile
    }
}
