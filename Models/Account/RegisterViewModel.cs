using System.ComponentModel.DataAnnotations;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Models.Account;

/// <summary>The sign-up form, shown after the user picked a role.</summary>
public sealed class RegisterViewModel
{
    /// <summary>Chosen on the previous screen; carried in a hidden field.</summary>
    public SignupRole Role { get; set; }

    [Required(ErrorMessage = "Enter your email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";

    // Firebase's own minimum is 6 characters; checking it here gives the error before the form is even sent.
    [Required(ErrorMessage = "Choose a password.")]
    [StringLength(128, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Confirm your password.")]
    [Compare(nameof(Password), ErrorMessage = "Passwords don't match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}
