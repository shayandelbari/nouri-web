using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>The signed-in restaurant's postings: /api/postings.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>All of them, at every branch and in every status.</summary>
    public async Task<IReadOnlyList<PostingResponse>> GetMyPostingsAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/postings", ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<List<PostingResponse>>(Json, ct))!;
    }

    /// <summary>Creates a draft: customers don't see it until it's published.</summary>
    public async Task<PostingResponse> CreatePostingAsync(PostingRequest body, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/postings", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<PostingResponse>(Json, ct))!;
    }

    /// <summary>Replaces what a draft says. The API answers 409 if it isn't a draft anymore, or if the branch is another one.</summary>
    public async Task<PostingResponse> UpdatePostingAsync(string id, PostingRequest body, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync($"api/postings/{Uri.EscapeDataString(id)}", body, Json, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<PostingResponse>(Json, ct))!;
    }

    /// <summary>Puts a draft on sale. The API refuses if the restaurant isn't approved, the branch isn't open or the time has passed.</summary>
    public async Task PublishPostingAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.PatchAsync($"api/postings/{Uri.EscapeDataString(id)}/publish", content: null, ct);
        await ThrowIfFailedAsync(response, ct);
    }

    /// <summary>Cancels a draft or an active posting.</summary>
    public async Task CancelPostingAsync(string id, CancellationToken ct = default)
    {
        using var response = await http.PatchAsync($"api/postings/{Uri.EscapeDataString(id)}/cancel", content: null, ct);
        await ThrowIfFailedAsync(response, ct);
    }
}
