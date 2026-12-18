using System.Globalization;
using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>The signed-in user's notification inbox, the same for every role: /api/me/notifications.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>Newest first. For the next page, pass the CreatedAt of the last one received as before.</summary>
    public async Task<IReadOnlyList<NotificationResponse>> GetNotificationsAsync(
        int limit, DateTimeOffset? before = null, CancellationToken ct = default)
    {
        var url = $"api/me/notifications?limit={limit}";
        if (before is { } cursor)
        {
            // "O" keeps every digit of the time. As UTC it ends in Z, which is what Spring's Instant expects.
            url += "&before=" + Uri.EscapeDataString(cursor.UtcDateTime.ToString("O", CultureInfo.InvariantCulture));
        }

        using var response = await http.GetAsync(url, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<NotificationResponse>>(Json, ct))!;
    }

    public async Task<long> GetUnreadNotificationCountAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/me/notifications/unread-count", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<UnreadCountResponse>(Json, ct))!.Count;
    }

    public async Task MarkNotificationReadAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.PatchAsync($"api/me/notifications/{Uri.EscapeDataString(id)}/read", null, ct);
        await ThrowIfFailedAsync(response, ct);
    }

    public async Task MarkAllNotificationsReadAsync(CancellationToken ct = default)
    {
        using var response = await http.PatchAsync("api/me/notifications/read", null, ct);
        await ThrowIfFailedAsync(response, ct);
    }
}
