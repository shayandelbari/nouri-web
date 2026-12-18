using System.Net;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Restaurant.Filters;
using Nouri.Web.Areas.Restaurant.Models;
using Nouri.Web.Areas.Restaurant.Services;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Restaurant.Controllers;

/// <summary>Puts food on sale at a branch. The lists of postings are on the dashboard and on each branch's page.</summary>
[RequireProfile]
public sealed class PostingsController(
    NouriApiClient api,
    CurrentRestaurant current,
    ILogger<PostingsController> logger) : RestaurantControllerBase(logger)
{
    /// <summary>The API's own limit (StorageService.MAX_IMAGE_BYTES).</summary>
    private const long MaxPhotoBytes = 5 * 1024 * 1024;

    // ---------- The form: a new posting, or an existing draft ----------

    /// <summary>Opened from a branch's page: the posting belongs to that branch.</summary>
    [HttpGet]
    public async Task<IActionResult> Create(string? branchId, CancellationToken ct)
    {
        var model = new PostingViewModel { BranchId = branchId ?? "" };
        if (await LoadChoicesAsync(model, ct) is { } problem)
        {
            return problem;
        }

        model.ExpiryDate = model.Branch!.NextClosing();
        model.FoodItemId = model.FoodItems.Count == 0 ? PostingViewModel.NewItemId : null;
        return View("Form", model);
    }

    [HttpPost]
    public Task<IActionResult> Create(PostingViewModel model, bool publish, CancellationToken ct) => SaveAsync(model, publish, ct);

    /// <summary>The same form, filled in with a draft. Once a posting is published it can't be edited.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken ct)
    {
        PostingResponse? posting;
        try
        {
            posting = (await api.GetMyPostingsAsync(ct)).FirstOrDefault(mine => mine.Id == id);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading a draft");
            return View("Unavailable");
        }

        if (posting is null)
        {
            return NotFound();
        }

        if (posting.Status != PostingStatus.Draft)
        {
            TempData.AddToast(ToastVariant.Warning, "Only drafts can be edited.");
            return RedirectToBranch(posting.BranchId);
        }

        var model = new PostingViewModel
        {
            Id = posting.Id,
            BranchId = posting.BranchId,
            FoodItemId = posting.FoodItemId,
            Price = posting.Price / 100m,
            Inventory = posting.Inventory,
            MaxPerOrder = posting.MaxPerOrder,
            ExpiryDate = MontrealTime.FromUtc(posting.ExpiryDate)
        };
        return await LoadChoicesAsync(model, ct) ?? View("Form", model);
    }

    [HttpPost]
    public Task<IActionResult> Edit(PostingViewModel model, bool publish, CancellationToken ct) => SaveAsync(model, publish, ct);

    /// <summary>
    /// Up to four calls: upload the photo and create the food item (only for a new one), create or update the draft,
    /// then publish it. If one fails, what's already saved is kept, so trying again doesn't save it twice.
    /// </summary>
    private async Task<IActionResult> SaveAsync(PostingViewModel model, bool publish, CancellationToken ct)
    {
        if (await LoadChoicesAsync(model, ct) is { } problem)
        {
            return problem;
        }

        Validate(model);
        if (!ModelState.IsValid || (model.IsNewItem && !await TryUploadPhotoAsync(model.NewItem, ct)))
        {
            return View("Form", model);
        }

        PostingResponse draft;
        try
        {
            if (model.IsNewItem)
            {
                var item = await api.CreateFoodItemAsync(ToRequest(model.NewItem), ct);

                // From here on it's an existing item: if the next call fails, the form comes back with it selected.
                model.FoodItems = [item, .. model.FoodItems];
                model.FoodItemId = item.Id;
                ModelState.Remove(nameof(model.FoodItemId));
            }

            var request = new PostingRequest(
                model.FoodItemId!,
                model.BranchId,
                Money.ToCents(model.Price!.Value),
                model.Inventory!.Value,
                model.MaxPerOrder,
                MontrealTime.ToUtc(model.ExpiryDate!.Value));
            draft = model.Id is null
                ? await api.CreatePostingAsync(request, ct)
                : await api.UpdatePostingAsync(model.Id, request, ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "saving a draft");
            return View("Form", model);
        }

        var name = model.FoodItems.First(item => item.Id == model.FoodItemId).Name;
        if (!publish)
        {
            TempData.AddToast(ToastVariant.Success, $"{name} is saved as a draft.");
            return RedirectToBranch(model.BranchId);
        }

        try
        {
            await api.PublishPostingAsync(draft.Id, ct);
            TempData.AddToast(ToastVariant.Success, $"Customers can order it until {MontrealTime.Describe(draft.ExpiryDate)}.", title: $"{name} is published");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "publishing a draft from the form", title: "Saved as a draft, but not published");
        }

        return RedirectToBranch(model.BranchId);
    }

    // ---------- Buttons on a branch's page. The API refuses a posting that isn't this restaurant's ----------

    [HttpPost]
    public async Task<IActionResult> Publish(string id, string branchId, CancellationToken ct)
    {
        try
        {
            await api.PublishPostingAsync(id, ct);
            TempData.AddToast(ToastVariant.Success, "Your posting is published.");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "publishing a posting");
        }

        return RedirectToBranch(branchId);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(string id, string branchId, CancellationToken ct)
    {
        try
        {
            await api.CancelPostingAsync(id, ct);
            TempData.AddToast(ToastVariant.Success, "The posting is cancelled.");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, "cancelling a posting");
        }

        return RedirectToBranch(branchId);
    }

    // ---------- Helpers ----------

    private RedirectToActionResult RedirectToBranch(string branchId) =>
        RedirectToAction("Details", "Branches", new { id = branchId, tab = BranchTab.Postings });

    /// <summary>Fills in what the form offers. Returns a page to answer with instead when there's no form to show, or null.</summary>
    private async Task<IActionResult?> LoadChoicesAsync(PostingViewModel model, CancellationToken ct)
    {
        try
        {
            // All four start right away and run at the same time, instead of one after the other.
            var branches = current.LoadBranchesAsync(ct);
            var items = api.GetMyFoodItemsAsync(ct);
            var categories = api.GetFoodCategoriesAsync(ct);
            var tags = api.GetFoodTagsAsync(ct);
            await Task.WhenAll(branches, items, categories, tags);

            model.Branch = (await branches).FirstOrDefault(branch => branch.Id == model.BranchId);
            model.FoodItems = (await items).Where(item => !item.Archived).OrderBy(item => item.Name).ToList();
            model.Categories = await categories;
            model.Tags = await tags;
            model.CanPublish = current.Profile!.Status == RestaurantStatus.Approved;
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading the posting form");
            return View("Unavailable");
        }

        // Not found also means another restaurant's: these are only the signed-in restaurant's branches.
        if (model.Branch is null)
        {
            return NotFound();
        }

        if (model.Branch.Status != BranchStatus.Open)
        {
            TempData.AddToast(ToastVariant.Warning, "Food can only be posted at an open branch.");
            return RedirectToBranch(model.BranchId);
        }

        return null;
    }

    /// <summary>The rules that the attributes on PostingViewModel can't express.</summary>
    private void Validate(PostingViewModel model)
    {
        long? regularPrice = null;
        if (model.IsNewItem)
        {
            ValidatePhoto(model.NewItem);
            regularPrice = model.NewItem.RegularPrice is { } price ? Money.ToCents(price) : null;
        }
        else
        {
            // The new item's fields are hidden and empty, so their errors don't count.
            foreach (var key in ModelState.Keys.Where(key => key.StartsWith(nameof(model.NewItem) + ".")).ToList())
            {
                ModelState.Remove(key);
            }

            var item = model.FoodItems.FirstOrDefault(saved => saved.Id == model.FoodItemId);
            regularPrice = item?.RegularPrice;
            if (item is null && model.FoodItemId is not null)
            {
                ModelState.AddModelError(nameof(model.FoodItemId), "This food item isn't available anymore. Choose another one.");
            }
        }

        if (model.Price is { } salePrice && Money.ToCents(salePrice) >= regularPrice)
        {
            ModelState.AddModelError(nameof(model.Price), $"The sale price must be lower than the regular price ({Money.Format(regularPrice.Value)}).");
        }

        if (model.ExpiryDate <= MontrealTime.Now)
        {
            ModelState.AddModelError(nameof(model.ExpiryDate), "The expiry date must be in the future.");
        }
    }

    private void ValidatePhoto(NewFoodItemViewModel item)
    {
        if (item.Photo is null && item.ImagePath is null)
        {
            ModelState.AddModelError("NewItem.Photo", "Add a photo of the food.");
        }
        else if (item.Photo?.Length > MaxPhotoBytes)
        {
            ModelState.AddModelError("NewItem.Photo", "The photo must be 5 MB or smaller.");
        }
    }

    /// <summary>Uploads the photo if one was picked, and stores its path in the model. False if it was refused.</summary>
    private async Task<bool> TryUploadPhotoAsync(NewFoodItemViewModel item, CancellationToken ct)
    {
        if (item.Photo is null)
        {
            return true; // already uploaded on an earlier try
        }

        try
        {
            var uploaded = await api.UploadImageAsync(item.Photo, ct);
            item.ImagePath = uploaded.ImagePath;
            item.ImageUrl = uploaded.Url;
            ModelState.Remove("NewItem.ImagePath"); // so the hidden field gets the new path, not what was posted
            return true;
        }
        catch (NouriApiException ex) when (ex.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.RequestEntityTooLarge)
        {
            ModelState.AddModelError("NewItem.Photo", ex.Message);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "photo upload");
        }

        return false;
    }

    private static FoodItemRequest ToRequest(NewFoodItemViewModel item) => new(
        item.Name,
        item.Description,
        Money.ToCents(item.RegularPrice!.Value),
        item.CategoryId,
        item.TagIds,
        item.ImagePath!,
        item.Allergens,
        item.MayContain.Except(item.Allergens).ToList()); // "contains" already says more than "may contain"
}
