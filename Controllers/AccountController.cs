using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;
using Nouri.Web.Models.Account;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.Auth;
using Nouri.Web.Services.Firebase;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Controllers;

/// <summary>Sign-up, login, finish-setup and logout. Form errors show as toasts, see ModelErrorsAsToastsAttribute.</summary>
[ModelErrorsAsToasts]
public sealed class AccountController(
    FirebaseAuthClient firebase,
    NouriApiClient api,
    ILogger<AccountController> logger) : Controller
{
    /// <summary>
    /// TempData key for a Firebase login that has no Nouri account yet (sign-up was interrupted).
    /// TempData lives in a cookie that ASP.NET encrypts, so the tokens can't be read or changed in the browser.
    /// </summary>
    private const string PendingSignupKey = "PendingSignup";

    /// <summary>TempData key for the address a reset link was just requested for, shown on the confirmation page.</summary>
    private const string ResetEmailKey = "ResetEmail";

    // ---------- Login ----------

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    /// <summary>
    /// 1. Firebase checks the email and password and returns tokens.
    /// 2. GET /api/me (with the new ID token) returns the user's Nouri account and role.
    /// 3. A login cookie is issued holding the account details and the tokens.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var tokens = await firebase.SignInAsync(model.Email, model.Password, ct);
            var me = await api.GetMeAsync(tokens.IdToken, ct);

            if (me is null)
            {
                // Firebase knows this user, but POST /api/me never happened (sign-up was interrupted).
                // Keep the tokens for a moment and let them pick a role to finish.
                TempData[PendingSignupKey] = JsonSerializer.Serialize(tokens);
                return RedirectToAction(nameof(FinishSetup));
            }

            if (await TrySignInAsync(me, tokens, model.RememberMe))
            {
                return RedirectToLocal(model.ReturnUrl);
            }
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "login");
        }

        return View(model);
    }

    // ---------- Forgot password ----------

    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    /// <summary>
    /// Firebase sends the email and hosts the page where the new password is chosen, so our part ends here.
    /// Redirecting after the POST means refreshing the confirmation page doesn't send another email.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await firebase.SendPasswordResetEmailAsync(model.Email, ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "password reset");
            return View(model);
        }

        TempData[ResetEmailKey] = model.Email;
        return RedirectToAction(nameof(ForgotPasswordSent));
    }

    [HttpGet]
    public IActionResult ForgotPasswordSent() =>
        // Peek, so the page still works after a refresh.
        TempData.Peek(ResetEmailKey) is string email
            ? View(model: email)
            : RedirectToAction(nameof(ForgotPassword));

    /// <summary>
    /// Settings: the same email, for someone who's signed in and wants a new password. It always goes to their own
    /// address, taken from the login cookie and never from the form.
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> SendPasswordReset(string? returnUrl, CancellationToken ct)
    {
        var email = User.FindFirstValue(ClaimTypes.Email)!;
        try
        {
            await firebase.SendPasswordResetEmailAsync(email, ct);
            TempData.AddToast(ToastVariant.Success, $"We sent a link to {email}.", title: "Check your email");
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            logger.LogWarning(ex, "Couldn't send a password reset email from settings");
            TempData.AddToast(ToastVariant.Error,
                ex is FirebaseAuthException ? ex.Message : "Couldn't reach the server. Please try again.");
        }

        return RedirectToLocal(returnUrl);
    }

    // ---------- Sign-up ----------

    /// <summary>
    /// Step 1, /Account/Register: choose client or restaurant.
    /// Step 2, /Account/Register?role=Restaurant: the email and password form for that role.
    /// An unknown role (like ?role=Admin) doesn't bind, so it falls back to step 1.
    /// </summary>
    [HttpGet]
    public IActionResult Register(SignupRole? role)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return role is null
            ? View("ChooseRole")
            : View(new RegisterViewModel { Role = role.Value });
    }

    /// <summary>Creates the Firebase login, then the Nouri account (POST /api/me), then signs the user in.</summary>
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        FirebaseTokens tokens;
        try
        {
            tokens = await firebase.SignUpAsync(model.Email, model.Password, ct);
        }
        catch (FirebaseAuthException ex) when (ex.Code == "EMAIL_EXISTS")
        {
            // Shown under the email field rather than at the top of the form.
            ModelState.AddModelError(nameof(model.Email), ex.Message);
            return View(model);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "sign-up");
            return View(model);
        }

        if (await TryCreateAccountAndSignInAsync(tokens, model.Role, ct))
        {
            TempData.AddToast(ToastVariant.Success, "Your account is ready.", title: "Welcome to Nouri!");
            return RedirectToAction("Index", "Home");
        }

        // The Firebase login exists but the Nouri account doesn't. Logging in will offer to finish it.
        ModelState.AddModelError(string.Empty,
            "Your login was created, but we couldn't finish setting up your account. Log in to try again.");
        return View(model);
    }

    // ---------- Finishing an interrupted sign-up ----------

    [HttpGet]
    public IActionResult FinishSetup()
    {
        // Peek reads without using it up, so the value is still there for the POST.
        return TempData.Peek(PendingSignupKey) is null
            ? RedirectToAction(nameof(Login))
            : View();
    }

    [HttpPost]
    public async Task<IActionResult> FinishSetup(SignupRole? role, CancellationToken ct)
    {
        if (role is null)
        {
            // Nothing (or something unknown) was picked: show the choice again.
            return RedirectToAction(nameof(FinishSetup));
        }

        if (TempData[PendingSignupKey] is not string json
            || JsonSerializer.Deserialize<FirebaseTokens>(json) is not { } tokens)
        {
            return RedirectToAction(nameof(Login));
        }

        if (await TryCreateAccountAndSignInAsync(tokens, role.Value, ct))
        {
            TempData.AddToast(ToastVariant.Success, "Your account is ready.", title: "Welcome to Nouri!");
            return RedirectToAction("Index", "Home");
        }

        // Keep the tokens so they can try again from this page.
        TempData.Keep(PendingSignupKey);
        return View();
    }

    // ---------- Logout and access denied ----------

    /// <summary>
    /// A POST (from a form with an anti-forgery token), never a link: otherwise any site could log users out
    /// just by embedding the URL in an image tag.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AuthCookie.Scheme);
        TempData.AddToast(ToastVariant.Info, "You've been logged out.");
        return RedirectToAction("Index", "Home");
    }

    /// <summary>Where [Authorize(Roles = ...)] sends a signed-in user who doesn't have the right role.</summary>
    [HttpGet]
    public IActionResult AccessDenied() => View();

    // ---------- Helpers ----------

    /// <summary>
    /// POST /api/me with the chosen role, then signs in. Adds a form error and returns false if it fails.
    /// A 409 means the account already exists (e.g. the form was submitted twice), so that account is used.
    /// </summary>
    private async Task<bool> TryCreateAccountAndSignInAsync(FirebaseTokens tokens, SignupRole role, CancellationToken ct)
    {
        try
        {
            MeResponse? me;
            try
            {
                me = await api.CreateMeAsync(tokens.IdToken, role, ct);
            }
            catch (NouriApiException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
            {
                me = await api.GetMeAsync(tokens.IdToken, ct);
            }

            return me is not null && await TrySignInAsync(me, tokens, rememberMe: false);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, "account setup");
            return false;
        }
    }

    /// <summary>Issues the login cookie, unless the account is suspended.</summary>
    private async Task<bool> TrySignInAsync(MeResponse me, FirebaseTokens tokens, bool rememberMe)
    {
        if (me.Status == AccountStatus.Suspended)
        {
            ModelState.AddModelError(string.Empty, "This account has been suspended.");
            return false;
        }

        await HttpContext.SignInAsync(
            AuthCookie.Scheme,
            AuthCookie.CreatePrincipal(me),
            AuthCookie.CreateProperties(tokens, rememberMe));
        return true;
    }

    /// <summary>The failures a user can cause or retry: bad credentials, an API error, or a server that's unreachable.</summary>
    private static bool IsExpected(Exception ex) =>
        ex is FirebaseAuthException or NouriApiException or HttpRequestException;

    /// <summary>Turns an expected failure into a message at the top of the form.</summary>
    private void AddError(Exception ex, string action)
    {
        switch (ex)
        {
            case FirebaseAuthException:
                ModelState.AddModelError(string.Empty, ex.Message);
                break;
            case NouriApiException apiError:
                logger.LogWarning(ex, "Nouri API error during {Action} ({Status})", action, apiError.StatusCode);
                ModelState.AddModelError(string.Empty, ex.Message);
                break;
            default:
                logger.LogError(ex, "Couldn't reach Firebase or the Nouri API during {Action}", action);
                ModelState.AddModelError(string.Empty, "Couldn't reach the server. Please try again.");
                break;
        }
    }

    /// <summary>
    /// Only follows return URLs on this site. A link like /Account/Login?returnUrl=https://evil.example
    /// would otherwise send people somewhere else right after they log in (an "open redirect").
    /// </summary>
    private IActionResult RedirectToLocal(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
}
