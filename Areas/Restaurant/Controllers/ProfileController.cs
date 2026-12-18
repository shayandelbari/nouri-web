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

/// <summary>Creates the restaurant's profile (onboarding) and edits it. Both pages share the same form fields.</summary>
public sealed class ProfileController(
    NouriApiClient api,
    CurrentRestaurant current,
    ILogger<ProfileController> logger) : RestaurantControllerBase(logger)
{
    /// <summary>The API's own limit (StorageService.MAX_IMAGE_BYTES). Checked here too, to skip a pointless upload.</summary>
    private const long MaxLogoBytes = 5 * 1024 * 1024;

    // ---------- Onboarding ----------

    [HttpGet]
    public async Task<IActionResult> Onboarding(CancellationToken ct)
    {
        try
        {
            if (await current.LoadAsync(ct) is not null)
            {
                return RedirectToDashboard(); // already done
            }
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "onboarding");
            return View(new ProfileViewModel());
        }

        return await OnboardingFormAsync(new ProfileViewModel(), ct);
    }

    /// <summary>
    /// 1. POST /api/images uploads the logo and returns its path.
    /// 2. POST /api/restaurants/me creates the profile with that path. It starts as Pending, until an admin approves it.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Onboarding(ProfileViewModel model, CancellationToken ct)
    {
        ValidateLogo(model);
        if (!ModelState.IsValid || !await TryUploadLogoAsync(model, ct))
        {
            return await OnboardingFormAsync(model, ct);
        }

        try
        {
            await api.CreateMyRestaurantAsync(ToRequest(model), ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            // 409 has two causes: the profile already exists (the form was sent twice), or the category was just
            // deactivated. Only the first one means onboarding is done.
            if (ex is NouriApiException { StatusCode: HttpStatusCode.Conflict } && await HasProfileAsync(ct))
            {
                return RedirectToDashboard();
            }

            AddError(ex, "onboarding");
            return await OnboardingFormAsync(model, ct);
        }

        TempData.AddToast(ToastVariant.Success, "An admin will review it before you can start selling.", title: "Profile sent");
        return RedirectToDashboard();
    }

    // ---------- Edit profile ----------

    /// <summary>The same form, filled in with the saved profile. Rejected restaurants use it to fix what the admin pointed out.</summary>
    [HttpGet]
    [RequireProfile]
    public async Task<IActionResult> Edit(CancellationToken ct)
    {
        var saved = current.Profile!; // [RequireProfile] loaded it
        return await EditFormAsync(new ProfileViewModel
        {
            Name = saved.Name,
            Phone = saved.Phone,
            CategoryId = saved.CategoryId,
            LogoPath = saved.Logo?.StoragePath
        }, ct);
    }

    /// <summary>PUT /api/restaurants/me. The API moves a Rejected restaurant back to Pending, so saving is also resubmitting.</summary>
    [HttpPost]
    [RequireProfile]
    public async Task<IActionResult> Edit(ProfileViewModel model, CancellationToken ct)
    {
        ValidateLogo(model);
        if (ModelState.IsValid && await TryUploadLogoAsync(model, ct))
        {
            try
            {
                var saved = await api.UpdateMyRestaurantAsync(ToRequest(model), ct);
                TempData.AddToast(
                    ToastVariant.Success,
                    saved.Status == RestaurantStatus.Pending
                        ? "An admin will review it before you can start selling."
                        : "Your changes were saved.",
                    title: "Profile updated");
                return RedirectToDashboard();
            }
            catch (Exception ex) when (IsExpected(ex))
            {
                AddError(ex, "saving the profile");
            }
        }

        // Something was refused: show the form again with what the user typed.
        return await EditFormAsync(model, ct);
    }

    // ---------- Helpers ----------

    private RedirectToActionResult RedirectToDashboard() => RedirectToAction("Index", "Home");

    private static RestaurantRequest ToRequest(ProfileViewModel model) =>
        new(model.Name, model.Phone, model.LogoPath!, model.CategoryId);

    /// <summary>There must be a logo: a new file, or one that's already uploaded.</summary>
    private void ValidateLogo(ProfileViewModel model)
    {
        if (model.Logo is null && model.LogoPath is null)
        {
            ModelState.AddModelError(nameof(model.Logo), "Add your logo.");
        }
        else if (model.Logo?.Length > MaxLogoBytes)
        {
            ModelState.AddModelError(nameof(model.Logo), "The logo must be 5 MB or smaller.");
        }
    }

    /// <summary>Uploads the logo if a file was picked, and stores its path in the model. False if it was refused.</summary>
    private async Task<bool> TryUploadLogoAsync(ProfileViewModel model, CancellationToken ct)
    {
        if (model.Logo is null)
        {
            return true; // keeping the one that's already uploaded
        }

        try
        {
            var uploaded = await api.UploadImageAsync(model.Logo, ct);
            model.LogoPath = uploaded.ImagePath;
            model.LogoUrl = uploaded.Url;

            // When a form is shown again, inputs take their value from ModelState (what was posted) before the model.
            // Removing the old entry lets the hidden field pick up the new path.
            ModelState.Remove(nameof(model.LogoPath));
            return true;
        }
        catch (NouriApiException ex) when (ex.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.RequestEntityTooLarge)
        {
            // Something is wrong with the file itself (like a PDF renamed to .png), so the message goes under the field.
            ModelState.AddModelError(nameof(model.Logo), ex.Message);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "logo upload");
        }

        return false;
    }

    private async Task<IActionResult> OnboardingFormAsync(ProfileViewModel model, CancellationToken ct)
    {
        await LoadCategoriesAsync(model, ct);
        return View(nameof(Onboarding), model);
    }

    private async Task<IActionResult> EditFormAsync(ProfileViewModel model, CancellationToken ct)
    {
        model.Saved = current.Profile;
        if (model.Saved?.Logo is { } logo && logo.StoragePath == model.LogoPath)
        {
            model.LogoUrl = logo.Url;
        }

        await LoadCategoriesAsync(model, ct);
        return View(nameof(Edit), model);
    }

    /// <summary>Fills in the category dropdown.</summary>
    private async Task LoadCategoriesAsync(ProfileViewModel model, CancellationToken ct)
    {
        try
        {
            model.Categories = await api.GetRestaurantCategoriesAsync(ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading categories");
        }
    }

    private async Task<bool> HasProfileAsync(CancellationToken ct)
    {
        try
        {
            return await current.LoadAsync(ct) is not null;
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            return false;
        }
    }
}
