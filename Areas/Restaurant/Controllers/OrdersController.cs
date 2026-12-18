using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Restaurant.Filters;
using Nouri.Web.Areas.Restaurant.Models;
using Nouri.Web.Areas.Restaurant.Services;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>Customers' orders: handing them over, cancelling them, and a branch's history. Waiting orders are also on the branch's page.</summary>
[RequireProfile]
public sealed class OrdersController(
    NouriApiClient api,
    CurrentRestaurant current,
    ILogger<OrdersController> logger) : RestaurantControllerBase(logger)
{
    private const int MaxReasonLength = 500; // the API's own limit (CancelRequest.java)

    /// <summary>Every paid order of one branch, finished ones included: /Restaurant/Orders?branchId={id}.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? branchId, CancellationToken ct)
    {
        try
        {
            var branch = (await current.LoadBranchesAsync(ct)).FirstOrDefault(mine => mine.Id == branchId);
            if (branch is null)
            {
                return NotFound();
            }

            var orders = (await current.LoadOrdersAsync(ct))
                .Where(order => order.BranchId == branchId)
                .OrderByDescending(order => order.PaidAt)
                .ToList();
            return View(new OrderHistoryViewModel(branch, orders));
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading the order history");
            return View("Unavailable");
        }
    }

    /// <summary>One order. The "New order" notification opens this page.</summary>
    [HttpGet]
    public async Task<IActionResult> Details(string id, CancellationToken ct)
    {
        try
        {
            var order = await api.GetOrderAsync(id, ct);
            return order is null ? NotFound() : View(order);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading an order");
            return View("Unavailable");
        }
    }

    /// <summary>The customer says their code, which proves the order is theirs. The API compares it: this site never knows the right one.</summary>
    [HttpPost]
    public async Task<IActionResult> ConfirmPickup(string id, string branchId, bool fromBranch, string? code, CancellationToken ct)
    {
        code = code?.Trim();
        if (code is not { Length: 6 } || !code.All(char.IsAsciiDigit))
        {
            TempData.AddToast(ToastVariant.Error, "Enter the customer's 6-digit pickup code.");
        }
        else
        {
            try
            {
                await api.ConfirmPickupAsync(id, code, ct);
                TempData.AddToast(ToastVariant.Success, "The order is picked up.");
                return RedirectToBranch(branchId); // ready for the next customer
            }
            catch (Exception ex) when (IsExpected(ex))
            {
                AddErrorToast(ex, "confirming a pickup");
            }
        }

        return fromBranch ? RedirectToBranch(branchId) : RedirectToOrder(id);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(string id, string? reason, CancellationToken ct)
    {
        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason) || reason.Length > MaxReasonLength)
        {
            TempData.AddToast(ToastVariant.Error, $"Enter a reason, in {MaxReasonLength} characters or fewer.");
            return RedirectToOrder(id);
        }

        try
        {
            await api.CancelOrderAsync(id, reason, ct);
            TempData.AddToast(ToastVariant.Success, "The customer is told why, and gets a full refund.", title: "Order cancelled");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "cancelling an order");
        }

        return RedirectToOrder(id);
    }

    // ---------- Helpers ----------

    private RedirectToActionResult RedirectToOrder(string id) => RedirectToAction(nameof(Details), new { id });

    private RedirectToActionResult RedirectToBranch(string branchId) =>
        RedirectToAction("Details", "Branches", new { id = branchId });
}
