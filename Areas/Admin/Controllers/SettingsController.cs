using Microsoft.AspNetCore.Mvc;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>/Admin/Settings: the account the admin is signed in with. Admins have no profile of their own.</summary>
public sealed class SettingsController(ILogger<SettingsController> logger) : AdminControllerBase(logger)
{
    [HttpGet]
    public IActionResult Index() => View();
}
