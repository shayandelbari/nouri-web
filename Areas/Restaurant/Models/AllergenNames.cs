using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>Every allergen a food can be marked with, and how it reads, in the order the form shows them.</summary>
public static class AllergenNames
{
    public static readonly IReadOnlyList<(Allergen Value, string Label)> All =
    [
        (Allergen.Peanuts, "Peanuts"),
        (Allergen.TreeNuts, "Tree nuts"),
        (Allergen.Sesame, "Sesame"),
        (Allergen.Milk, "Milk"),
        (Allergen.Eggs, "Eggs"),
        (Allergen.Fish, "Fish"),
        (Allergen.CrustaceansShellfish, "Crustaceans and shellfish"),
        (Allergen.Soy, "Soy"),
        (Allergen.WheatGluten, "Wheat and gluten"),
        (Allergen.Mustard, "Mustard"),
        (Allergen.Sulphites, "Sulphites")
    ];
}
