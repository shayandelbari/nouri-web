using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>
/// What every controller in the Admin area shares: the area, the role check and the error handling.
/// Inheriting from this is what keeps other roles out, so every controller in this area must.
/// Same idea as the API's @AdminOnly.
/// </summary>
[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
[ModelErrorsAsToasts]
public abstract class AdminControllerBase(ILogger logger) : Controller
{
    /// <summary>An error the API answered with, or an API that can't be reached.</summary>
    protected static bool IsExpected(Exception ex) => ex is NouriApiException or HttpRequestException;

    /// <summary>Adds a form-level error, which ModelErrorsAsToasts shows as a toast.</summary>
    protected void AddError(Exception ex, string action)
    {
        logger.LogWarning(ex, "Nouri API call failed during {Action}", action);
        ModelState.AddModelError(string.Empty, MessageFor(ex));
    }

    /// <summary>
    /// For actions that redirect instead of showing a view: ModelErrorsAsToasts only sees views,
    /// so the error is queued as a toast for the page the redirect lands on.
    /// </summary>
    protected void AddErrorToast(Exception ex, string action)
    {
        logger.LogWarning(ex, "Nouri API call failed during {Action}", action);
        TempData.AddToast(ToastVariant.Error, MessageFor(ex));
    }

    /// <summary>
    /// For forms that redirect instead of showing a view, like the ones in popovers: the page that loads next has the
    /// popover closed, so an error under the field would never be seen. The messages go in toasts instead.
    /// True if there was one.
    /// </summary>
    protected bool ToastIfInvalid()
    {
        var messages = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct().ToList();
        foreach (var message in messages)
        {
            TempData.AddToast(ToastVariant.Error, message);
        }

        return messages.Count > 0;
    }

    private static string MessageFor(Exception ex) =>
        ex is NouriApiException ? ex.Message : "Couldn't reach the server. Please try again.";
}
