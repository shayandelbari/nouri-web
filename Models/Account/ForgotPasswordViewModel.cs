using System.ComponentModel.DataAnnotations;

namespace Nouri.Web.Models.Account;

/// <summary>The "forgot password" form: where to send the reset link.</summary>
public sealed class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Enter your email.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";
}
