using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Models.Account;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.Auth;
using Nouri.Web.Services.Firebase;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Controllers;

public sealed class AccountController(
    FirebaseAuthClient firebase,
    NouriApiClient api,
    ILogger<AccountController> logger) : Controller
{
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
                // The sign-up commit will send them to the role picker to finish instead.
                ModelState.AddModelError(string.Empty, "Your account setup isn't finished yet.");
                return View(model);
            }

            if (me.Status == AccountStatus.Suspended)
            {
                ModelState.AddModelError(string.Empty, "This account has been suspended.");
                return View(model);
            }

            await HttpContext.SignInAsync(
                AuthCookie.Scheme,
                AuthCookie.CreatePrincipal(me),
                AuthCookie.CreateProperties(tokens, model.RememberMe));

            return RedirectToLocal(model.ReturnUrl);
        }
        catch (FirebaseAuthException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (NouriApiException ex)
        {
            logger.LogWarning(ex, "Nouri API rejected /api/me during login ({Status})", ex.StatusCode);
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Couldn't reach Firebase or the Nouri API during login");
            ModelState.AddModelError(string.Empty, "Couldn't reach the server. Please try again.");
        }

        return View(model);
    }

    /// <summary>
    /// A POST (from a form with an anti-forgery token), never a link: otherwise any site could log users out
    /// just by embedding the URL in an image tag.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(AuthCookie.Scheme);
        return RedirectToAction("Index", "Home");
    }

    /// <summary>Where [Authorize(Roles = ...)] sends a signed-in user who doesn't have the right role.</summary>
    [HttpGet]
    public IActionResult AccessDenied() => View();

    /// <summary>
    /// Only follows return URLs on this site. A link like /Account/Login?returnUrl=https://evil.example
    /// would otherwise send people somewhere else right after they log in (an "open redirect").
    /// </summary>
    private IActionResult RedirectToLocal(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
}
