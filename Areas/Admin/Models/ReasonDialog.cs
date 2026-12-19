using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Admin.Models;

/// <summary>
/// The popover that asks for a reason before rejecting or suspending a restaurant (Views/Restaurants/_ReasonDialog).
/// Id must be unique on the page. Action is the RestaurantsController action the form posts to.
/// The form always posts to RestaurantsController, so other pages (like Reports) can use it too: set ReturnUrl to come back.
/// </summary>
public sealed record ReasonDialog(
    string Id,
    string Action,
    string RestaurantId,
    RestaurantStatus ReturnStatus,
    string Title,
    string Description,
    string SubmitLabel,
    string? ReturnUrl = null);
