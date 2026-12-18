namespace Nouri.Web.Models.Api;

/// <summary>
/// A food the restaurant makes, described once and posted as often as needed. Archived ones can't be posted.
/// The parts of FoodItemResponse.java that the web shows.
/// </summary>
public sealed record FoodItemResponse(
    string Id,
    string Name,
    string CategoryName,
    long RegularPrice, // cents
    bool Archived,
    ImageResponse? Image);
