using System.ComponentModel.DataAnnotations;

namespace Nouri.Web.Models.Account;

/// <summary>
/// The login form. The attributes drive both the server-side check (ModelState) and,
/// through jquery-validation-unobtrusive, the same check in the browser before submitting.
/// </summary>
public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Enter your email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Keep me signed in")]
    public bool RememberMe { get; set; }

    /// <summary>The page the user tried to open before being sent to login, if any.</summary>
    public string? ReturnUrl { get; set; }
}
