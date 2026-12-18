using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>Reviews of restaurants: /api/reviews.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>Admin: a restaurant's reviews in every status, hidden ones included.</summary>
    public async Task<IReadOnlyList<ReviewResponse>> GetAllRestaurantReviewsAsync(string restaurantId, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"api/reviews/restaurant/{Uri.EscapeDataString(restaurantId)}/all", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<ReviewResponse>>(Json, ct))!;
    }

    /// <summary>Admin: hides a review from everyone (Visible becomes Hidden), or shows it again.</summary>
    public async Task<ReviewResponse> SetReviewVisibleAsync(string id, bool visible, CancellationToken ct = default)
    {
        var action = visible ? "show" : "hide";
        using var response = await http.PatchAsync($"api/reviews/{Uri.EscapeDataString(id)}/{action}", null, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<ReviewResponse>(Json, ct))!;
    }
}
