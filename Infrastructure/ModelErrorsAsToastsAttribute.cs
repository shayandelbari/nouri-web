using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nouri.Web.Models;

namespace Nouri.Web.Infrastructure;

/// <summary>
/// Shows form-level errors as error toasts instead of a box at the top of the form, so the form keeps its layout.
/// Form-level errors are the ones not tied to a field, added with ModelState.AddModelError(string.Empty, ...):
/// wrong password, server unreachable, suspended account...
///
/// Errors about one field (empty email, passwords that don't match, email already used) stay under that field
/// through asp-validation-for, because they point at what to fix.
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

        // The empty key holds the errors that belong to the whole form rather than to one field.
        if (!context.ModelState.TryGetValue(string.Empty, out var formErrors))
        {
            return;
        }

        var messages = formErrors.Errors
            .Select(error => error.ErrorMessage)
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .Distinct();

        foreach (var message in messages)
        {
            // Read by _Toasts.cshtml later in this same request, so the toast shows on the page being returned.
            controller.TempData.AddToast(ToastVariant.Error, message);
        }
    }
}
