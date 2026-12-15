using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Nouri.Web.Services.Auth;

namespace Nouri.Web.Services.NouriApi;

/// <summary>
/// Adds "Authorization: Bearer &lt;ID token&gt;" to every request NouriApiClient sends, using the token in the
/// signed-in user's cookie. Controllers and the API client never deal with tokens themselves.
///
/// A message handler sits in the HttpClient's pipeline: it sees each request before it leaves (like middleware,
/// but for outgoing calls). Registered in Program.cs with AddHttpMessageHandler.
///
/// Requests that already have an Authorization header (the /api/me calls made during login and sign-up,
/// before the cookie exists) are left alone.
/// </summary>
public sealed class BearerTokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        if (request.Headers.Authorization is null && httpContextAccessor.HttpContext is { } httpContext)
        {
            // Reads the token from the cookie, already refreshed by AuthCookieEvents if it was about to expire.
            var idToken = await httpContext.GetTokenAsync(AuthCookie.Scheme, AuthCookie.IdToken);
            if (idToken is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", idToken);
            }
        }

        return await base.SendAsync(request, ct);
    }
}
