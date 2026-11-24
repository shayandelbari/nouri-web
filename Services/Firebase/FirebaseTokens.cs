namespace Nouri.Web.Services.Firebase;

/// <summary>
/// What a successful sign-up, sign-in or token refresh gives us.
/// IdToken: proves who the user is to the Spring API (sent as "Authorization: Bearer ..."). Lasts about an hour.
/// RefreshToken: long-lived; exchanged for a new IdToken when the old one is about to expire.
/// </summary>
public sealed record FirebaseTokens(
    string Uid,
    string IdToken,
    string RefreshToken,
    DateTimeOffset ExpiresAt);
