using System.Net;
using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>The signed-in restaurant's branches: /api/branches.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>All of them, including closed ones.</summary>
    public async Task<IReadOnlyList<BranchResponse>> GetMyBranchesAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/branches/me", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<BranchResponse>>(Json, ct))!;
    }

    /// <summary>One branch, or null if it doesn't exist. Can be another restaurant's: check RestaurantId.</summary>
    public async Task<BranchResponse?> GetBranchAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"api/branches/{Uri.EscapeDataString(id)}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await ThrowIfFailedAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<BranchResponse>(Json, ct);
    }

    /// <summary>Replaces the branch's address, phone and hours. The API answers 400 if it can't find a new address.</summary>
    public async Task<BranchResponse> UpdateBranchAsync(string id, BranchRequest body, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync($"api/branches/{Uri.EscapeDataString(id)}", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<BranchResponse>(Json, ct))!;
    }

    /// <summary>Reopens, pauses or closes a branch. The API answers 409 if it still has draft or active postings.</summary>
    public async Task<BranchResponse> SetBranchStatusAsync(string id, BranchStatus status, CancellationToken ct = default)
    {
        var action = status switch
        {
            BranchStatus.Open => "open",
            BranchStatus.TemporarilyClosed => "pause",
            _ => "close"
        };
        using var response = await http.PatchAsync($"api/branches/{Uri.EscapeDataString(id)}/{action}", content: null, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<BranchResponse>(Json, ct))!;
    }

    /// <summary>Creates a branch. It starts as Open. The API answers 400 if it can't find the address.</summary>
    public async Task<BranchResponse> CreateBranchAsync(BranchRequest body, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/branches", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<BranchResponse>(Json, ct))!;
    }
}
