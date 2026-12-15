using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.Firebase;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Services.Auth;

/// <summary>
/// Keeps the Firebase ID token in the login cookie fresh.
///
/// The cookie lasts 14 days, but the ID token inside it expires after about an hour. On every request,
/// ASP.NET calls ValidatePrincipal while reading the cookie. When the token is close to expiring, this:
///   1. swaps the refresh token for a new ID token (Firebase),
///   2. re-reads the account (GET /api/me), so role or status changes show up within the hour,
///   3. writes both back into the cookie.
/// If Firebase refuses the refresh token (account disabled or deleted, password changed), the user is signed out.
///
/// Registered in Program.cs with options.EventsType, so it can use dependency injection like any other service.
/// </summary>
public sealed class AuthCookieEvents(
    FirebaseAuthClient firebase,
    NouriApiClient api,
    ILogger<AuthCookieEvents> logger) : CookieAuthenticationEvents
{
    /// <summary>Refresh a little before expiry, so a token never runs out in the middle of a request.</summary>
    private static readonly TimeSpan RefreshBeforeExpiry = TimeSpan.FromMinutes(5);

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var refreshToken = context.Properties.GetTokenValue(AuthCookie.RefreshToken);
        var expiresAtText = context.Properties.GetTokenValue(AuthCookie.ExpiresAt);

        if (refreshToken is null
            || !DateTimeOffset.TryParse(expiresAtText, CultureInfo.InvariantCulture, DateTimeStyles.None, out var expiresAt))
        {
            // A cookie without tokens can't be used to call the API, so treat it as logged out.
            await SignOutAsync(context);
            return;
        }

        if (expiresAt - DateTimeOffset.UtcNow > RefreshBeforeExpiry)
        {
            return; // Still fresh: nothing to do. This is the case for almost every request.
        }

        var ct = context.HttpContext.RequestAborted;
        try
        {
            var tokens = await firebase.RefreshAsync(refreshToken, ct);
            var me = await api.GetMeAsync(tokens.IdToken, ct);

            if (me is null || me.Status == AccountStatus.Suspended)
            {
                await SignOutAsync(context);
                return;
            }

            AuthCookie.StoreTokens(context.Properties, tokens);
            context.ReplacePrincipal(AuthCookie.CreatePrincipal(me)); // picks up a changed role
            context.ShouldRenew = true;                                 // re-issue the cookie with the new contents
        }
        catch (FirebaseAuthException ex)
        {
            logger.LogInformation("Signing out: Firebase refused the refresh token ({Code})", ex.Code);
            await SignOutAsync(context);
        }
        catch (Exception ex) when (ex is HttpRequestException or NouriApiException)
        {
            // Firebase or the API is unreachable right now. Keep the user signed in and try again on the next request.
            logger.LogWarning(ex, "Couldn't refresh the Firebase token; will retry on the next request");
        }
    }

    private static async Task SignOutAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();                                         // treat this request as logged out
        await context.HttpContext.SignOutAsync(AuthCookie.Scheme);         // and delete the cookie
    }
}
