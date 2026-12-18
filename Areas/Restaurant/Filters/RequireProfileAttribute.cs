using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nouri.Web.Areas.Restaurant.Services;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Restaurant.Filters;

/// <summary>
/// Only lets restaurants that finished onboarding in, and sends the others to it. Same idea as the API's @RestaurantOnly.
/// Put it on a controller, or on an action. After it, CurrentRestaurant.Profile is never null.
///
/// A filter runs before the action, so the actions don't each have to repeat this check.
/// </summary>
public sealed class RequireProfileAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Attributes can't have constructor injection, so the services are requested by hand.
        var services = context.HttpContext.RequestServices;

        try
        {
            var profile = await services.GetRequiredService<CurrentRestaurant>().LoadAsync(context.HttpContext.RequestAborted);
            if (profile is null)
            {
                context.Result = new RedirectToActionResult("Onboarding", "Profile", new { area = "Restaurant" });
                return; // not calling next() means the action never runs
            }
        }
        catch (Exception ex) when (ex is NouriApiException or HttpRequestException && context.Controller is Controller)
        {
            services.GetRequiredService<ILogger<RequireProfileAttribute>>()
                .LogWarning(ex, "Couldn't load the signed-in restaurant");

            context.HttpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Result = ((Controller)context.Controller).View("Unavailable");
            return;
        }

        await next();
    }
}
