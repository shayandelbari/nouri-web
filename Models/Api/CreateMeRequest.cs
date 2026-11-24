namespace Nouri.Web.Models.Api;

/// <summary>Body of POST /api/me, sent once right after Firebase sign-up. Mirrors CreateMeRequest.java.</summary>
public sealed record CreateMeRequest(SignupRole Role);

/// <summary>The roles a person can pick for themselves. Admin is deliberately missing, like in the backend.</summary>
public enum SignupRole
{
    Client,
    Restaurant
}
