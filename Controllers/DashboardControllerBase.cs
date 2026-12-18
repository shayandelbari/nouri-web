using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Controllers;

/// <summary>
/// The error handling every area's controllers share. Each area has its own base class on top of this one, which adds
/// the area and the role check: RestaurantControllerBase and AdminControllerBase. Inherit from those, not from this.
/// </summary>
[ModelErrorsAsToasts]
public abstract class DashboardControllerBase(ILogger logger) : Controller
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
