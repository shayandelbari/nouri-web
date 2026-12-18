namespace Nouri.Web.Areas.Admin.Models;

/// <summary>/Admin: what needs an admin's attention. A count is null when the API couldn't be reached.</summary>
public sealed record DashboardViewModel(int? PendingRestaurants);
