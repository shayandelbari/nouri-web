using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Controllers;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>
/// What every controller in the Restaurant area shares: the area and the role check. The error handling comes from DashboardControllerBase.
/// Inheriting from this is what keeps other roles out, so every controller in this area must.
/// Pages that need a finished profile also add [RequireProfile].
/// </summary>
[Area("Restaurant")]
[Authorize(Roles = nameof(UserRole.Restaurant))]
public abstract class RestaurantControllerBase(ILogger logger) : DashboardControllerBase(logger);
