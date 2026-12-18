namespace Nouri.Web.Models.Api;

/// <summary>
/// A client's review of a picked-up order. Label is its short title, Score goes from 1 to 5, Reply is the
/// restaurant's answer. Mirrors ReviewResponse.java (the client's id stays on the server).
/// </summary>
public sealed record ReviewResponse(
    string Id,
    string TransactionId,
    string RestaurantId,
    string? BranchId,
    string? Label,
    string? Description,
    int Score,
    ReviewStatus Status,
    string? Reply,
    DateTimeOffset? CreatedAt);

/// <summary>Mirrors Review.ReviewStatus in the backend. Only admins can hide a review.</summary>
public enum ReviewStatus
{
    Visible,
    Hidden
}
