using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Nouri.Web.Services.NouriApi;

/// <summary>
/// Calls the Spring Boot API. Its base address comes from NouriApiOptions (set up in Program.cs).
///
/// "partial" means the class is spread over several files, which the compiler joins into one.
/// This file has what every call shares; the calls are in NouriApiClient.{Area}.cs, one file per area of the API.
/// Once the user is signed in, BearerTokenHandler adds the ID token to each call.
/// </summary>
public sealed partial class NouriApiClient(HttpClient http)
{
    /// <summary>
    /// Matches the JSON Spring sends: camelCase properties (the Web defaults) and enums as
    /// UPPER_SNAKE_CASE strings, so "RESTAURANT" becomes UserRole.Restaurant and back.
    /// </summary>
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) }
    };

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
