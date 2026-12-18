namespace Nouri.Web.Models.Api;

/// <summary>
/// A food item on sale at one branch. The parts of PostingResponse.java that the web shows.
/// FoodName, BranchName and Image are copied when it's published, so they're null on a draft.
/// </summary>
public sealed record PostingResponse(
    string Id,
    string FoodItemId,
    string BranchId,
    long OriginalPrice, // cents
    long Price,         // cents
    int Inventory,
    int? MaxPerOrder,
    PostingStatus Status,
    DateTimeOffset ExpiryDate,
    string? FoodName,
    string? BranchName,
    ImageResponse? Image);

/// <summary>Mirrors Posting.PostingStatus in the backend.</summary>
public enum PostingStatus
{
    Draft,
    Active,
    SoldOut,
    Expired,
    Cancelled
}
