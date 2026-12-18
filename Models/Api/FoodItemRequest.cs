namespace Nouri.Web.Models.Api;

/// <summary>Body of POST /api/food-items. ImagePath comes from POST /api/images. Mirrors FoodItemRequest.java.</summary>
public sealed record FoodItemRequest(
    string Name,
    string? Description,
    long RegularPrice, // cents
    string CategoryId,
    IReadOnlyList<string> TagIds,
    string ImagePath,
    IReadOnlyList<Allergen> Allergens,
    IReadOnlyList<Allergen> MayContain);

/// <summary>Mirrors Allergen.java.</summary>
public enum Allergen
{
    Peanuts,
    TreeNuts,
    Sesame,
    Milk,
    Eggs,
    Fish,
    CrustaceansShellfish,
    Soy,
    WheatGluten,
    Mustard,
    Sulphites
}
