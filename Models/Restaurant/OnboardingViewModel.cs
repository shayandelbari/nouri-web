using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Models.Restaurant;

/// <summary>The form a new restaurant fills in once, right after sign-up.</summary>
public sealed class OnboardingViewModel
{
    [Required(ErrorMessage = "Enter your restaurant's name.")]
    [StringLength(100, ErrorMessage = "Use 100 characters or fewer.")]
    [Display(Name = "Restaurant name")]
    public string Name { get; set; } = "";

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [Display(Name = "Phone (optional)")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public string CategoryId { get; set; } = "";

    /// <summary>The chosen file. Not [Required], because LogoPath can stand in for it; the controller checks that one is there.</summary>
    public IFormFile? Logo { get; set; }

    /// <summary>
    /// Set once the logo is uploaded, and carried in a hidden field. Browsers empty file inputs when a form is
    /// shown again, so without this a later error would force the user to pick the same file twice.
    /// Safe to trust the browser with: the API refuses a path that isn't this account's own upload.
    /// </summary>
    public string? LogoPath { get; set; }

    /// <summary>The dropdown's options. Filled in by the controller, never read from the form.</summary>
    [BindNever]
    public IReadOnlyList<RestaurantCategoryResponse> Categories { get; set; } = [];
}
