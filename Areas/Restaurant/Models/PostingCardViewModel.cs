using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>
/// A posting in a list. Drafts don't have a copy of the food's name and photo yet, so those come from the food item.
/// </summary>
public sealed record PostingCardViewModel(PostingResponse Posting, string FoodName, string? ImageUrl)
{
    /// <summary>The API can still say Active after the expiry date, so that's checked too.</summary>
    public bool IsActive => Posting.Status == PostingStatus.Active && Posting.ExpiryDate > DateTimeOffset.UtcNow;

    public bool IsDraft => Posting.Status == PostingStatus.Draft;

    public int PercentOff => (int)(100 - Posting.Price * 100 / Math.Max(Posting.OriginalPrice, 1));
}
