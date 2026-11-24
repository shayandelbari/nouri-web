using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.Firebase;

namespace Nouri.Web.Services.Auth;

/// <summary>
/// Builds what goes inside the login cookie. ASP.NET encrypts the cookie and marks it HttpOnly,
/// so browser JavaScript can't read anything in it.
/// - Claims: who the user is (uid, email, role). Available everywhere as `User`, e.g. User.IsInRole("Restaurant").
/// - Tokens: the Firebase ID and refresh tokens, so the server can call the Spring API as this user.
/// </summary>
public static class AuthCookie
{
    public const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;

    // Names the tokens are saved under inside the cookie.
    public const string IdToken = "id_token";
    public const string RefreshToken = "refresh_token";
    public const string ExpiresAt = "expires_at";

    public static ClaimsPrincipal CreatePrincipal(MeResponse me)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, me.Uid),
            new(ClaimTypes.Name, me.Email),
            new(ClaimTypes.Email, me.Email),
            // The enum's name ("Client", "Restaurant", "Admin"), so pages can use
            // [Authorize(Roles = nameof(UserRole.Restaurant))] with no magic strings.
            new(ClaimTypes.Role, me.Role.ToString()),
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme));
    }

    public static AuthenticationProperties CreateProperties(FirebaseTokens tokens, bool rememberMe)
    {
        var properties = new AuthenticationProperties
        {
            // true: the cookie survives closing the browser, until it expires.
            // false: the browser deletes it when it closes.
            IsPersistent = rememberMe
        };

        StoreTokens(properties, tokens);
        return properties;
    }

    /// <summary>Saves (or replaces) the Firebase tokens inside the cookie's properties.</summary>
    public static void StoreTokens(AuthenticationProperties properties, FirebaseTokens tokens)
    {
        properties.StoreTokens(
        [
            new AuthenticationToken { Name = IdToken, Value = tokens.IdToken },
            new AuthenticationToken { Name = RefreshToken, Value = tokens.RefreshToken },
            new AuthenticationToken { Name = ExpiresAt, Value = tokens.ExpiresAt.ToString("o", CultureInfo.InvariantCulture) },
        ]);
    }
}
