using System.ComponentModel.DataAnnotations;

namespace Nouri.Web.Options;

/// <summary>
/// Where the Spring Boot API lives. Bound from the "NouriApi" config section.
/// Development: appsettings.Development.json (local backend). Production: appsettings.Production.json (deployed backend).
/// The NouriApi__BaseUrl environment variable overrides both.
/// </summary>
public sealed class NouriApiOptions
{
    public const string SectionName = "NouriApi";

    [Required(ErrorMessage = "NouriApi:BaseUrl is missing. Set it in appsettings or with the NouriApi__BaseUrl environment variable.")]
    [Url(ErrorMessage = "NouriApi:BaseUrl must be a full URL, like http://localhost:8080.")]
    public string BaseUrl { get; set; } = "";
}
