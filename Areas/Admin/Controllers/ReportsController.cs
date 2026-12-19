using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>
/// /Admin/Reports: what clients reported about restaurants. Admins don't answer reports one by one, like in
/// ReportService.java: the decision is whether to suspend a flagged restaurant, which resolves its open reports.
/// Suspending posts to RestaurantsController.Suspend, which comes back here.
/// </summary>
public sealed class ReportsController(NouriApiClient api, ILogger<ReportsController> logger) : AdminControllerBase(logger)
{
    [HttpGet]
    public async Task<IActionResult> Index(ReportsTab tab = ReportsTab.Flagged, CancellationToken ct = default)
    {
        try
        {
            // Both lists are small, and the tab counts need both.
            var flagged = await api.GetFlaggedRestaurantsAsync(ct);
            var reports = await api.GetAllReportsAsync(ct);

            return View(new ReportListViewModel
            {
                Tab = tab,
                Flagged = flagged,
                Reports = tab switch
                {
                    ReportsTab.Open => reports.Where(r => r.Status == ReportStatus.Open).ToList(),
                    ReportsTab.Resolved => reports.Where(r => r.Status == ReportStatus.Resolved).ToList(),
                    _ => []
                },
                Counts = new Dictionary<ReportsTab, int>
                {
                    [ReportsTab.Flagged] = flagged.Count,
                    [ReportsTab.Open] = reports.Count(r => r.Status == ReportStatus.Open),
                    [ReportsTab.Resolved] = reports.Count(r => r.Status == ReportStatus.Resolved)
                }
            });
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading reports");
            return View(new ReportListViewModel { Tab = tab });
        }
    }
}
