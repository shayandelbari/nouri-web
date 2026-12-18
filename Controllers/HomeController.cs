using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Controllers;

public class HomeController : Controller
{
    /// <summary>Sign-up and login end here, so this is where restaurants and admins are sent on to their own area.</summary>
    public IActionResult Index()
    {
        if (User.IsInRole(nameof(UserRole.Restaurant)))
        {
            return RedirectToAction("Index", "Home", new { area = "Restaurant" });
        }

        if (User.IsInRole(nameof(UserRole.Admin)))
        {
            return RedirectToAction("Index", "Home", new { area = "Admin" });
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
