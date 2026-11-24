using System.ComponentModel.DataAnnotations;

namespace Nouri.Web.Options;

/// <summary>
/// Firebase settings. Bound from the "Firebase" config section.
/// The Web API key is kept out of git: user-secrets in development, the Firebase__WebApiKey
/// environment variable in deployment. See README.md.
/// </summary>
public sealed class FirebaseOptions
{
    public const string SectionName = "Firebase";

    [Required(ErrorMessage = "Firebase:WebApiKey is missing. Run: dotnet user-secrets set \"Firebase:WebApiKey\" \"<your key>\" (see README.md).")]
    public string WebApiKey { get; set; } = "";
}
