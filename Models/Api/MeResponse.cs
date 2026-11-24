namespace Nouri.Web.Models.Api;

/// <summary>What GET/POST /api/me return: the signed-in user's account. Mirrors MeResponse.java.</summary>
public sealed record MeResponse(
    string Uid,
    string Email,
    UserRole Role,
    AccountStatus Status,
    DateTimeOffset? CreatedAt);

/// <summary>Mirrors User.UserRole in the backend. JSON sends these as "ADMIN", "CLIENT", "RESTAURANT".</summary>
public enum UserRole
{
    Admin,
    Client,
    Restaurant
}

/// <summary>Mirrors User.AccountStatus in the backend.</summary>
public enum AccountStatus
{
    Active,
    Suspended
}
