using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>
/// Calls the Spring Boot API. Its base address comes from NouriApiOptions (set up in Program.cs).
/// </summary>
public sealed class NouriApiClient(HttpClient http)
{
    /// <summary>
    /// Matches the JSON Spring sends: camelCase properties (the Web defaults) and enums as
    /// UPPER_SNAKE_CASE strings, so "RESTAURANT" becomes UserRole.Restaurant and back.
    /// </summary>
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) }
    };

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

    /// <summary>
    /// Spring errors use the standard "problem details" format:
    /// { "status": 409, "title": "Conflict", "detail": "An account already exists for this user" }.
    /// </summary>
    private static async Task ThrowIfFailedAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        ProblemDetails? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Json, ct);
        }
        catch (JsonException)
        {
            // Not a problem-details body (for example, a 401 from Spring Security has no body).
        }

        var message = problem?.Detail ?? problem?.Title ?? $"The server returned {(int)response.StatusCode}.";
        throw new NouriApiException(response.StatusCode, message);
    }
}
