using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>The restaurant profile form, used by onboarding (new profile) and by Edit profile.</summary>
public sealed class ProfileViewModel
{
    [Required(ErrorMessage = "Enter your restaurant's name.")]
    [StringLength(100, ErrorMessage = "The name must be 100 characters or fewer.")]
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
    /// Set once there is an uploaded logo, and carried in a hidden field. Browsers empty file inputs when a form is
    /// shown again, so without this a later error would force the user to pick the same file twice.
    /// Safe to trust the browser with: the API refuses a path that isn't this account's own upload.
    /// </summary>
    public string? LogoPath { get; set; }

    /// <summary>The uploaded logo's address, for the preview. Null if there's none yet.</summary>
    [BindNever]
    public string? LogoUrl { get; set; }

    /// <summary>The profile as it's saved now. Null during onboarding. Edit profile uses it to show why a profile was rejected.</summary>
    [BindNever]
    public RestaurantResponse? Saved { get; set; }

    /// <summary>The dropdown's options. Filled in by the controller, never read from the form.</summary>
    [BindNever]
    public IReadOnlyList<RestaurantCategoryResponse> Categories { get; set; } = [];
}
