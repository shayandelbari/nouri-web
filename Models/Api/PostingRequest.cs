namespace Nouri.Web.Models.Api;

/// <summary>Body of POST /api/postings and PUT /api/postings/{id}: which food item, at which branch, for how much and until when. Mirrors PostingRequest.java.</summary>
public sealed record PostingRequest(
    string FoodItemId,
    string BranchId,
    long Price, // cents
    int Inventory,
    int? MaxPerOrder,
    DateTime ExpiryDate); // UTC, the end of the pickup window
