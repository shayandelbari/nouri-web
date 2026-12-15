using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Nouri.Web.Options;

namespace Nouri.Web.Services.Firebase;

/// <summary>
/// Talks to Firebase Authentication through its REST API. There's no Firebase sign-in SDK for .NET,
/// so this is how a server-rendered app signs users in. Reference: https://firebase.google.com/docs/reference/rest/auth
/// </summary>
public sealed class FirebaseAuthClient(HttpClient http, IOptions<FirebaseOptions> options)
{
    private const string IdentityToolkitUrl = "https://identitytoolkit.googleapis.com/v1/accounts";
    private const string SecureTokenUrl = "https://securetoken.googleapis.com/v1/token";

    private string ApiKey => options.Value.WebApiKey;

    /// <summary>Creates a Firebase account and signs it in.</summary>
    public async Task<FirebaseTokens> SignUpAsync(string email, string password, CancellationToken ct = default)
    {
        var body = new { email, password, returnSecureToken = true };
        var result = await PostJsonAsync<SignInResponse>($"{IdentityToolkitUrl}:signUp?key={ApiKey}", body, ct);
        return result.ToTokens();
    }

    /// <summary>Signs in with email and password.</summary>
    public async Task<FirebaseTokens> SignInAsync(string email, string password, CancellationToken ct = default)
    {
        var body = new { email, password, returnSecureToken = true };
        var result = await PostJsonAsync<SignInResponse>($"{IdentityToolkitUrl}:signInWithPassword?key={ApiKey}", body, ct);
        return result.ToTokens();
    }

    /// <summary>Swaps a refresh token for a fresh ID token (and possibly a new refresh token).</summary>
    public async Task<FirebaseTokens> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        // This endpoint takes a form body, not JSON.
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["refresh_token"] = refreshToken
        });

        using var response = await http.PostAsync($"{SecureTokenUrl}?key={ApiKey}", form, ct);
        await ThrowIfFailedAsync(response, ct);

        var result = (await response.Content.ReadFromJsonAsync<RefreshResponse>(ct))!;
        return new FirebaseTokens(result.UserId, result.IdToken, result.RefreshToken, ExpiresAt(result.ExpiresIn));
    }

    /// <summary>
    /// Asks Firebase to email the user a password-reset link. The link opens a page hosted by Firebase,
    /// where they choose the new password.
    /// Succeeds even if no usable account has this email: telling the caller would let anyone check who uses Nouri.
    /// </summary>
    public async Task SendPasswordResetEmailAsync(string email, CancellationToken ct = default)
    {
        var body = new { requestType = "PASSWORD_RESET", email };
        using var response = await http.PostAsJsonAsync($"{IdentityToolkitUrl}:sendOobCode?key={ApiKey}", body, ct);
        try
        {
            await ThrowIfFailedAsync(response, ct);
        }
        catch (FirebaseAuthException ex) when (ex.Code is "EMAIL_NOT_FOUND" or "USER_DISABLED")
        {
            // Firebase only says this when email enumeration protection is off. Keep it to ourselves.
        }
    }

    private async Task<T> PostJsonAsync<T>(string url, object body, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync(url, body, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<T>(ct))!;
    }

    /// <summary>
    /// Firebase errors look like { "error": { "code": 400, "message": "EMAIL_EXISTS" } }.
    /// Some messages add details after the code ("WEAK_PASSWORD : Password should be ..."), so keep only the code.
    /// </summary>
    private static async Task ThrowIfFailedAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        ErrorEnvelope? envelope = null;
        try
        {
            envelope = await response.Content.ReadFromJsonAsync<ErrorEnvelope>(ct);
        }
        catch (System.Text.Json.JsonException)
        {
            // Not Firebase's usual error JSON; fall through to the generic message.
        }

        var code = envelope?.Error?.Message?.Split(' ')[0] ?? $"HTTP_{(int)response.StatusCode}";
        throw FirebaseAuthException.FromCode(code);
    }

    private static DateTimeOffset ExpiresAt(string expiresInSeconds) =>
        DateTimeOffset.UtcNow.AddSeconds(int.Parse(expiresInSeconds));

    // ----- Firebase's JSON shapes -----

    /// <summary>Sign-up and sign-in responses (camelCase JSON).</summary>
    private sealed record SignInResponse(string LocalId, string IdToken, string RefreshToken, string ExpiresIn)
    {
        public FirebaseTokens ToTokens() => new(LocalId, IdToken, RefreshToken, ExpiresAt(ExpiresIn));
    }

    /// <summary>Refresh response. This endpoint uses snake_case, unlike the others.</summary>
    private sealed record RefreshResponse(
        [property: JsonPropertyName("user_id")] string UserId,
        [property: JsonPropertyName("id_token")] string IdToken,
        [property: JsonPropertyName("refresh_token")] string RefreshToken,
        [property: JsonPropertyName("expires_in")] string ExpiresIn);

    private sealed record ErrorEnvelope(ErrorBody? Error);

    private sealed record ErrorBody(int Code, string? Message);
}
