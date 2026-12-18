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

/// <summary>One branch, a place where food is picked up: its page, adding, editing, pausing and closing it. The dashboard lists them all.</summary>
[RequireProfile]
public sealed class BranchesController(
    NouriApiClient api,
    CurrentRestaurant current,
    ILogger<BranchesController> logger) : RestaurantControllerBase(logger)
{
    /// <summary>The branch's own page, where its work happens: /Restaurant/Branches/Details/{id}?tab=Postings.</summary>
    [HttpGet]
    public async Task<IActionResult> Details(string id, BranchTab tab, CancellationToken ct)
    {
        var (branch, problem) = await FindAsync(id, ct);
        if (problem is not null)
        {
            return problem;
        }

        IReadOnlyList<OrderResponse>? waitingOrders = null;
        try
        {
            waitingOrders = (await current.LoadOrdersAsync(ct)).Where(order => order.BranchId == id).WaitingForPickup();
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading a branch's orders"); // the rest of the page still works
        }

        IReadOnlyList<PostingCardViewModel>? postings = null;
        try
        {
            if (tab == BranchTab.Postings)
            {
                postings = (await current.LoadPostingsAsync(ct)).Where(posting => posting.Posting.BranchId == id).ToList();
            }
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading a branch's postings");
        }

        return View(new BranchPageViewModel(branch!, tab, waitingOrders, postings));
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
            var created = await api.CreateBranchAsync(ToRequest(model, specialHours: []), ct);
            TempData.AddToast(ToastVariant.Success, $"Customers will see it as {current.Profile!.Name} - {created.Name}.", title: "Branch added");
            return RedirectToDashboard();
        }
        catch (NouriApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            // The form already checked everything else, so a 400 is about the address: mark that field.
            ModelState.AddModelError(nameof(model.Address), ex.Message);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "creating a branch");
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken ct)
    {
        var (branch, problem) = await FindAsync(id, ct);
        return problem ?? View(BranchViewModel.From(branch!));
    }

    /// <summary>PUT /api/branches/{id}. It replaces everything, so what the form doesn't show is sent back as it was.</summary>
    [HttpPost]
    public async Task<IActionResult> Edit(string id, BranchViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (branch, problem) = await FindAsync(id, ct);
        if (problem is not null)
        {
            return problem;
        }

        try
        {
            var updated = await api.UpdateBranchAsync(id, ToRequest(model, branch!.SpecialHours), ct);
            TempData.AddToast(ToastVariant.Success, $"{updated.Name} is up to date.", title: "Branch saved");
            return RedirectToAction(nameof(Details), new { id, tab = BranchTab.Details });
        }
        catch (NouriApiException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            ModelState.AddModelError(nameof(model.Address), ex.Message); // same as in Create
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "editing a branch");
        }

        return View(model);
    }

    /// <summary>The dashboard's buttons: reopens, pauses or closes a branch. The API refuses if it isn't this restaurant's, or still has postings.</summary>
    [HttpPost]
    public async Task<IActionResult> SetStatus(string id, BranchStatus? status, CancellationToken ct)
    {
        if (status is null)
        {
            return BadRequest();
        }

        try
        {
            var branch = await api.SetBranchStatusAsync(id, status.Value, ct);
            TempData.AddToast(ToastVariant.Success, branch.Status switch
            {
                BranchStatus.Open => $"{branch.Name} is open again.",
                BranchStatus.TemporarilyClosed => $"{branch.Name} is paused.",
                _ => $"{branch.Name} is closed. You can reopen it from here."
            });
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "changing a branch's status");
        }

        return RedirectToDashboard();
    }

    /// <summary>The restaurant's branch, or the page to answer with instead.</summary>
    private async Task<(BranchResponse? Branch, IActionResult? Problem)> FindAsync(string id, CancellationToken ct)
    {
        try
        {
            var branch = await api.GetBranchAsync(id, ct);

            // The API shows any branch to anyone (clients need that), so check that it's this restaurant's.
            return branch is null || branch.RestaurantId != current.Profile!.Id ? (null, NotFound()) : (branch, null);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading a branch");
            return (null, View("Unavailable"));
        }
    }

    private RedirectToActionResult RedirectToDashboard() => RedirectToAction("Index", "Home");

    /// <summary>Only the days that are open are sent: a day without hours is a closed day.</summary>
    private static BranchRequest ToRequest(BranchViewModel model, IReadOnlyList<SpecialHours> specialHours) => new(
        new BranchLocationRequest(model.Address),
        model.Phone,
        model.Hours
            .Where(day => day.IsOpen)
            .Select(day => new WorkingHoursRequest(day.Day, day.Opens!.Value, day.Closes!.Value))
            .ToList(),
        specialHours);
}
