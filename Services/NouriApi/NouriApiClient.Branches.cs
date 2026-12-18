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

    /// <summary>Creates a branch. It starts as Open. The API answers 400 if it can't find the address.</summary>
    public async Task<BranchResponse> CreateBranchAsync(BranchRequest body, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/branches", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<BranchResponse>(Json, ct))!;
    }
}
