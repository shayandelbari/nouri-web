using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>The admin's dashboard, /Admin: what's waiting for a decision.</summary>
public sealed class HomeController(NouriApiClient api, ILogger<HomeController> logger) : AdminControllerBase(logger)
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        int? pending = null;
        try
        {
            var restaurants = await api.GetAllRestaurantsAsync(ct);
            pending = restaurants.Count(r => r.Status == RestaurantStatus.Pending);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading the dashboard");
        }

        return View(new DashboardViewModel(pending));
    }
}
