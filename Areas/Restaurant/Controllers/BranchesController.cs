using System.Net;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Restaurant.Filters;
using Nouri.Web.Areas.Restaurant.Models;
using Nouri.Web.Areas.Restaurant.Services;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>One branch, a place where food is picked up: its page, and adding a new one. The dashboard lists them all.</summary>
[RequireProfile]
public sealed class BranchesController(
    NouriApiClient api,
    CurrentRestaurant current,
    ILogger<BranchesController> logger) : RestaurantControllerBase(logger)
{
    /// <summary>The branch's own page, where its work happens: /Restaurant/Branches/Details/{id}.</summary>
    [HttpGet]
    public async Task<IActionResult> Details(string id, CancellationToken ct)
    {
        BranchResponse? branch;
        try
        {
            branch = await api.GetBranchAsync(id, ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading a branch");
            return View("Unavailable");
        }

        // The API shows any branch to anyone (clients need that), so check that it's this restaurant's.
        return branch is null || branch.RestaurantId != current.Profile!.Id ? NotFound() : View(branch);
    }

    [HttpGet]
    public IActionResult Create() => View(BranchViewModel.Blank());

    /// <summary>POST /api/branches. The API finds the address on the map before it saves the branch.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(BranchViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var created = await api.CreateBranchAsync(ToRequest(model), ct);
            TempData.AddToast(ToastVariant.Success, $"{created.Name} is ready.", title: "Branch added");
            return RedirectToDashboard();
        }
        catch (NouriApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            // The form already checked everything else, so a 400 means the address wasn't found: show it under that field.
            ModelState.AddModelError(nameof(model.Address), ex.Message);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "creating a branch");
        }

        return View(model);
    }

    private RedirectToActionResult RedirectToDashboard() => RedirectToAction("Index", "Home");

    /// <summary>Only the days that are open are sent: a day without hours is a closed day.</summary>
    private static BranchRequest ToRequest(BranchViewModel model) => new(
        model.Name,
        new BranchLocationRequest(model.Address),
        model.Phone,
        model.Hours
            .Where(day => day.IsOpen)
            .Select(day => new WorkingHoursRequest(day.Day, day.Opens!.Value, day.Closes!.Value))
            .ToList());
}
