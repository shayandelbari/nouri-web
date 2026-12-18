using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>
/// What every controller in the Restaurant area shares: the area, the role check and the error handling.
/// Inheriting from this is what keeps other roles out, so every controller in this area must.
/// Pages that need a finished profile also add [RequireProfile].
/// </summary>
[Area("Restaurant")]
[Authorize(Roles = nameof(UserRole.Restaurant))]
[ModelErrorsAsToasts]
public abstract class RestaurantControllerBase(ILogger logger) : Controller
{
    /// <summary>An error the API answered with, or an API that can't be reached.</summary>
    protected static bool IsExpected(Exception ex) => ex is NouriApiException or HttpRequestException;

    /// <summary>For actions that return a view: adds an error about the whole form, which ModelErrorsAsToasts shows as a toast.</summary>
    protected void AddError(Exception ex, string action) =>
        ModelState.AddModelError(string.Empty, LogAndExplain(ex, action));

    /// <summary>For actions that redirect: ModelState is gone after a redirect, but a toast in TempData isn't.</summary>
    protected void AddErrorToast(Exception ex, string action, string? title = null) =>
        TempData.AddToast(ToastVariant.Error, LogAndExplain(ex, action), title);

    private string LogAndExplain(Exception ex, string action)
    {
        logger.LogWarning(ex, "Nouri API call failed during {Action}", action);
        return ex is NouriApiException ? ex.Message : "Couldn't reach the server. Please try again.";
    }
}
