using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Restaurant.Filters;
using Nouri.Web.Areas.Restaurant.Models;
using Nouri.Web.Areas.Restaurant.Services;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>The restaurant's dashboard, /Restaurant: its active postings, and a card for each branch.</summary>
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

        IReadOnlyList<PostingCardViewModel>? activePostings = null;
        try
        {
            activePostings = (await current.LoadPostingsAsync(ct)).Where(posting => posting.IsActive).ToList();
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading postings");
        }

        return View(new DashboardViewModel(current.Profile!, activePostings, branches)); // [RequireProfile] loaded the profile
    }
}
