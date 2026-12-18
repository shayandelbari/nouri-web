using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Restaurant.Filters;
using Nouri.Web.Areas.Restaurant.Services;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>/Restaurant/Settings: the restaurant's profile and the account it's signed in with.</summary>
[RequireProfile]
public sealed class SettingsController(CurrentRestaurant current, ILogger<SettingsController> logger)
    : RestaurantControllerBase(logger)
{
    [HttpGet]
    public IActionResult Index() => View(current.Profile);
}
