using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nouri.Web.Models;

namespace Nouri.Web.Infrastructure;

/// <summary>
/// Shows a form's errors in one toast: those about a field (email already used, address not found) and those about
/// the whole form (wrong password, server unreachable), added with ModelState.AddModelError(string.Empty, ...).
/// Errors with a field's name also give that field a red border, through the asp-for tag helper.
///
/// The browser checks most fields before the form is sent, and shows those errors the same way: see form-errors.js.
///
/// Put it on a controller or an action: [ModelErrorsAsToasts].
/// </summary>
public sealed class ModelErrorsAsToastsAttribute : ResultFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ViewResult || context.Controller is not Controller controller)
        {
            return;
        }

        var messages = context.ModelState.Values
            .SelectMany(entry => entry.Errors)
            .Select(error => error.ErrorMessage)
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .Distinct()
            .ToList();

        if (messages.Count == 0)
        {
            return;
        }

        // Read by _Toasts.cshtml later in this same request, so the toast shows on the page being returned.
        controller.TempData.AddToast(
            ToastVariant.Error,
            string.Join('\n', messages),
            title: messages.Count > 1 ? "Please fix these" : null);
    }
}
