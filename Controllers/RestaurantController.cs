using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Models.Restaurant;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Controllers;

/// <summary>The signed-in restaurant's home page, onboarding and profile. Other roles are sent to Access denied.</summary>
[Authorize(Roles = nameof(UserRole.Restaurant))]
[ModelErrorsAsToasts]
public sealed class RestaurantController(
    NouriApiClient api,
    ILogger<RestaurantController> logger) : Controller
{
    /// <summary>The API's own limit (StorageService.MAX_IMAGE_BYTES). Checked here too, to skip a pointless upload.</summary>
    private const long MaxLogoBytes = 5 * 1024 * 1024;

    /// <summary>The restaurant's home page. Sends restaurants without a profile to onboarding.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        RestaurantResponse? restaurant = null;
        try
        {
            restaurant = await api.GetMyRestaurantAsync(ct);
            if (restaurant is null)
            {
                return RedirectToAction(nameof(Onboarding));
            }
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading the restaurant");
        }

        return View(restaurant); // null only when the API failed; the view says so
    }

    // ---------- Onboarding ----------

    [HttpGet]
    public async Task<IActionResult> Onboarding(CancellationToken ct)
    {
        try
        {
            if (await api.GetMyRestaurantAsync(ct) is not null)
            {
                return RedirectToAction(nameof(Index)); // already done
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
                return RedirectToAction(nameof(Index));
            }

            AddError(ex, "onboarding");
            return await OnboardingFormAsync(model, ct);
        }

        TempData.AddToast(ToastVariant.Success, "An admin will review it before you can start selling.", title: "Profile sent");
        return RedirectToAction(nameof(Index));
    }

    // ---------- Edit profile ----------

    /// <summary>The same form, filled in with the saved profile. Rejected restaurants use it to fix what the admin pointed out.</summary>
    [HttpGet]
    public async Task<IActionResult> EditProfile(CancellationToken ct)
    {
        try
        {
            var restaurant = await api.GetMyRestaurantAsync(ct);
            if (restaurant is null)
            {
                return RedirectToAction(nameof(Onboarding));
            }

            return await EditFormAsync(new ProfileViewModel
            {
                Name = restaurant.Name,
                Phone = restaurant.Phone,
                CategoryId = restaurant.CategoryId,
                LogoPath = restaurant.Logo?.StoragePath
            }, restaurant, ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading the profile");
            return View(nameof(Index)); // without a model, it says the restaurant couldn't be loaded
        }
    }

    /// <summary>PUT /api/restaurants/me. The API moves a Rejected restaurant back to Pending, so saving is also resubmitting.</summary>
    [HttpPost]
    public async Task<IActionResult> EditProfile(ProfileViewModel model, CancellationToken ct)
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
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) when (IsExpected(ex))
            {
                AddError(ex, "saving the profile");
            }
        }

        // Something was refused: show the form again with what the user typed.
        RestaurantResponse? restaurant = null;
        try
        {
            restaurant = await api.GetMyRestaurantAsync(ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "loading the profile");
        }

        return await EditFormAsync(model, restaurant, ct);
    }

    // ---------- Helpers ----------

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

    private async Task<IActionResult> EditFormAsync(ProfileViewModel model, RestaurantResponse? saved, CancellationToken ct)
    {
        model.Saved = saved;
        if (saved?.Logo is { } logo && logo.StoragePath == model.LogoPath)
        {
            model.LogoUrl = logo.Url;
        }

        await LoadCategoriesAsync(model, ct);
        return View(nameof(EditProfile), model);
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
            return await api.GetMyRestaurantAsync(ct) is not null;
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            return false;
        }
    }

    /// <summary>An error the API answered with, or an API that can't be reached.</summary>
    private static bool IsExpected(Exception ex) => ex is NouriApiException or HttpRequestException;

    /// <summary>Adds a form-level error, which ModelErrorsAsToasts shows as a toast.</summary>
    private void AddError(Exception ex, string action)
    {
        logger.LogWarning(ex, "Nouri API call failed during {Action}", action);
        ModelState.AddModelError(string.Empty,
            ex is NouriApiException ? ex.Message : "Couldn't reach the server. Please try again.");
    }
}
