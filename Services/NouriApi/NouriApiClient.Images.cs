using System.Net.Http.Json;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Services.NouriApi;

/// <summary>Image uploads: /api/images.</summary>
public sealed partial class NouriApiClient
{
    /// <summary>Uploads a JPG, PNG or WebP (5 MB at most). Send the returned ImagePath when saving whatever shows the image.</summary>
    public async Task<ImageUploadResponse> UploadImageAsync(IFormFile file, CancellationToken ct = default)
    {
        // Streams the file through to the API, without saving it on this server.
        // "file" is the part name ImageController.java expects. The API ignores the file name and makes its own.
        using var content = new MultipartFormDataContent
        {
            { new StreamContent(file.OpenReadStream()), "file", "upload" }
        };

        using var response = await http.PostAsync("api/images", content, ct);
        await ThrowIfFailedAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<ImageUploadResponse>(Json, ct))!;
    }
}
