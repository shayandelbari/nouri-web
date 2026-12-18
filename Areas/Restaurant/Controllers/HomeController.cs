using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Restaurant.Filters;
using Nouri.Web.Areas.Restaurant.Services;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>The restaurant's dashboard, /Restaurant.</summary>
[RequireProfile]
public sealed class HomeController(CurrentRestaurant current, ILogger<HomeController> logger)
    : RestaurantControllerBase(logger)
{
    [HttpGet]
    public IActionResult Index() => View(current.Profile);
}
