using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Controllers;

public class HomeController : Controller
{
    /// <summary>Sign-up and login end here, so this is where restaurants are sent on to their own home page.</summary>
    public IActionResult Index()
    {
        if (User.IsInRole(nameof(UserRole.Restaurant)))
        {
            return RedirectToAction("Index", "Restaurant");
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
