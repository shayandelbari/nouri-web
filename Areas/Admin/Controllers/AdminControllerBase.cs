using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Controllers;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>
/// What every controller in the Admin area shares: the area and the role check. The error handling comes from DashboardControllerBase.
/// Inheriting from this is what keeps other roles out, so every controller in this area must.
/// Same idea as the API's @AdminOnly.
/// </summary>
[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public abstract class AdminControllerBase(ILogger logger) : DashboardControllerBase(logger)
{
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
}
