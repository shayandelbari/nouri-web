using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>
/// The posting form, for a new posting and for editing a draft. The food is either one the restaurant already has (FoodItemId) or a new one (NewItem).
/// The other fields are about this posting only, so they're asked every time.
/// </summary>
public sealed class PostingViewModel
{
    /// <summary>The value of FoodItemId when a new item is being described.</summary>
    public const string NewItemId = "new";

    /// <summary>The draft being edited, from the address (/Postings/Edit/{id}). Null for a new posting.</summary>
    public string? Id { get; set; }

    [Required(ErrorMessage = "Choose a food item, or add a new one.")]
    public string? FoodItemId { get; set; }

    public NewFoodItemViewModel NewItem { get; set; } = new();

    /// <summary>The branch whose page the form was opened from. It can't be changed, here or later.</summary>
    public string BranchId { get; set; } = "";

    [Required(ErrorMessage = "Enter the sale price.")]
    [Range(0.01, 10000, ErrorMessage = "The sale price must be between $0.01 and $10,000.")]
    [Display(Name = "Sale price ($)")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Enter the quantity available.")]
    [Range(1, 1000, ErrorMessage = "The quantity must be between 1 and 1,000.")]
    [Display(Name = "Quantity available")]
    public int? Inventory { get; set; }

    [Range(1, 1000, ErrorMessage = "The max per order must be between 1 and 1,000.")]
    [Display(Name = "Max per order (optional)")]
    public int? MaxPerOrder { get; set; }

    /// <summary>When the posting ends, which is also the end of pickup. Montreal time.</summary>
    [Required(ErrorMessage = "Enter the posting's expiry date.")]
    [Display(Name = "Posting expiry date")]
    public DateTime? ExpiryDate { get; set; }

    public bool IsNewItem => FoodItemId == NewItemId;

    // ---------- What the form offers. Filled in by the controller, never read from the form ----------

    [BindNever]
    public BranchResponse? Branch { get; set; }

    [BindNever]
    public IReadOnlyList<FoodItemResponse> FoodItems { get; set; } = [];

    [BindNever]
    public IReadOnlyList<FoodCategoryResponse> Categories { get; set; } = [];

    [BindNever]
    public IReadOnlyList<FoodTagResponse> Tags { get; set; } = [];

    /// <summary>False until an admin approves the restaurant: it can only save drafts.</summary>
    [BindNever]
    public bool CanPublish { get; set; }
}

/// <summary>A food item described while posting it. It's saved on its own, so it can be picked next time.</summary>
public sealed class NewFoodItemViewModel
{
    [Required(ErrorMessage = "Enter the food's name.")]
    [StringLength(100, ErrorMessage = "The name must be 100 characters or fewer.")]
    public string Name { get; set; } = "";

    [StringLength(500, ErrorMessage = "The description must be 500 characters or fewer.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Enter the regular price.")]
    [Range(0.01, 10000, ErrorMessage = "The regular price must be between $0.01 and $10,000.")]
    [Display(Name = "Regular price ($)")]
    public decimal? RegularPrice { get; set; }

    [Required(ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public string CategoryId { get; set; } = "";

    public List<string> TagIds { get; set; } = [];
    public List<Allergen> Allergens { get; set; } = [];
    public List<Allergen> MayContain { get; set; } = [];

    /// <summary>The chosen file. Not [Required], because ImagePath can stand in for it.</summary>
    public IFormFile? Photo { get; set; }

    /// <summary>Set once the photo is uploaded, so a later error doesn't make the user pick it again. See ProfileViewModel.LogoPath.</summary>
    public string? ImagePath { get; set; }

    [BindNever]
    public string? ImageUrl { get; set; }
}
