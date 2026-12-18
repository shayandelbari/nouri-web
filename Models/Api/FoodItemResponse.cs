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

/// <summary>A category a food item can have. Mirrors FoodCategoryResponse.java.</summary>
public sealed record FoodCategoryResponse(string Id, string Name, bool Active);

/// <summary>A label a food item can have, like Vegan. Mirrors FoodTagResponse.java.</summary>
public sealed record FoodTagResponse(string Id, string Name, bool Active);
