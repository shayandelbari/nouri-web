using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>Reports clients file about restaurants: /api/reports. Only the admin calls are here.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>Admin: every report, open and resolved, newest first.</summary>
    public async Task<IReadOnlyList<ReportResponse>> GetAllReportsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/reports", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<ReportResponse>>(Json, ct))!;
    }

    /// <summary>Admin: the approved restaurants with enough open reports to need a decision, most reported first.</summary>
    public async Task<IReadOnlyList<FlaggedRestaurantResponse>> GetFlaggedRestaurantsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/reports/flagged", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<FlaggedRestaurantResponse>>(Json, ct))!;
    }
}
