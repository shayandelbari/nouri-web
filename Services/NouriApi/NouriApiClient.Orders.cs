using System.Net;
using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>Orders placed at the signed-in restaurant's branches: /api/transactions.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>All of them, at every branch and in every status, including unpaid ones.</summary>
    public async Task<IReadOnlyList<OrderResponse>> GetMyOrdersAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/transactions/restaurant", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<OrderResponse>>(Json, ct))!;
    }

    /// <summary>One order, or null if it doesn't exist or is another restaurant's (the API answers 403 for those).</summary>
    public async Task<OrderResponse?> GetOrderAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"api/transactions/{Uri.EscapeDataString(id)}", ct);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
        {
            return null;
        }

        await ThrowIfFailedAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<OrderResponse>(Json, ct);
    }

    /// <summary>Marks a paid order as picked up. The API answers 409 if the code is wrong or the order isn't waiting anymore.</summary>
    public async Task ConfirmPickupAsync(string id, string pickupCode, CancellationToken ct = default)
    {
        using var response = await http.PatchAsJsonAsync(
            $"api/transactions/{Uri.EscapeDataString(id)}/pickup", new PickupRequest(pickupCode), Json, ct);
        await ThrowIfFailedAsync(response, ct);
    }

    /// <summary>Cancels an order that wasn't picked up. The API puts the food back on sale, refunds the customer and tells them why.</summary>
    public async Task CancelOrderAsync(string id, string reason, CancellationToken ct = default)
    {
        using var response = await http.PatchAsJsonAsync(
            $"api/transactions/{Uri.EscapeDataString(id)}/restaurant-cancel", new CancelOrderRequest(reason), Json, ct);
        await ThrowIfFailedAsync(response, ct);
    }
}
