namespace Nouri.Web.Services.Firebase;

/// <summary>
/// A request to Firebase Auth was rejected. Code is Firebase's own error code (like "EMAIL_EXISTS");
/// Message is safe to show the user as-is.
/// </summary>
public sealed class FirebaseAuthException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;

    /// <summary>Turns Firebase's error codes into messages a user can act on.</summary>
    public static FirebaseAuthException FromCode(string code) => new(code, code switch
    {
        "EMAIL_EXISTS" => "An account with this email already exists.",
        "INVALID_EMAIL" => "Enter a valid email address.",
        "WEAK_PASSWORD" => "Password must be at least 6 characters.",
        // With email enumeration protection (on by default), Firebase doesn't say whether the email or the
        // password was wrong, so neither do we. The older codes are kept in case it's turned off.
        "INVALID_LOGIN_CREDENTIALS" or "EMAIL_NOT_FOUND" or "INVALID_PASSWORD" => "Email or password is incorrect.",
        "USER_DISABLED" => "This account has been disabled.",
        "TOO_MANY_ATTEMPTS_TRY_LATER" or "RESET_PASSWORD_EXCEED_LIMIT" => "Too many attempts. Please try again later.",
        "TOKEN_EXPIRED" or "INVALID_REFRESH_TOKEN" or "USER_NOT_FOUND" => "Your session has expired. Please sign in again.",
        "OPERATION_NOT_ALLOWED" => "Email and password sign-in isn't enabled in the Firebase project.",
        _ => "Something went wrong. Please try again."
    });
}
