using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>The signed-in user's account: /api/me.</summary>
public sealed partial class NouriApiClient
{
    // The /api/me calls take the ID token as a parameter because they run during login and sign-up,
    // before the user has a login cookie to read it from.

    /// <summary>
    /// The signed-in user's account, or null when Firebase knows them but POST /api/me never happened
    /// (for example, the network dropped halfway through sign-up).
    /// </summary>
    public async Task<MeResponse?> GetMeAsync(string idToken, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", idToken);

        using var response = await http.SendAsync(request, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await ThrowIfFailedAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<MeResponse>(Json, ct);
    }

    /// <summary>Creates the Nouri account (profile + role) for a freshly signed-up Firebase user.</summary>
    public async Task<MeResponse> CreateMeAsync(string idToken, SignupRole role, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/me")
        {
            Content = JsonContent.Create(new CreateMeRequest(role), options: Json)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", idToken);

        using var response = await http.SendAsync(request, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<MeResponse>(Json, ct))!;
    }
}
