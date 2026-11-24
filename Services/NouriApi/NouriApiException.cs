using System.Net;

namespace Nouri.Web.Services.NouriApi;

/// <summary>
/// The Spring API answered with an error. Message comes from its "problem details" body
/// (the "detail" field set in GlobalExceptionHandler.java), so it's already user-friendly.
/// </summary>
public sealed class NouriApiException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
