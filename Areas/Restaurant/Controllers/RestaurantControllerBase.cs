using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Infrastructure;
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

    /// <summary>Adds a form-level error, which ModelErrorsAsToasts shows as a toast.</summary>
    protected void AddError(Exception ex, string action)
    {
        logger.LogWarning(ex, "Nouri API call failed during {Action}", action);
        ModelState.AddModelError(string.Empty,
            ex is NouriApiException ? ex.Message : "Couldn't reach the server. Please try again.");
    }
}
