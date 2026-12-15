using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Nouri.Web.Models;

namespace Nouri.Web.Infrastructure;

/// <summary>
/// Lets controllers queue toasts:
///     TempData.AddToast(ToastVariant.Success, "Branch saved");
///     return RedirectToAction(nameof(Index));
/// TempData survives one redirect (it's kept in an encrypted cookie), so the toast appears on the next page
/// that renders, whether the action redirects or returns a view. _Toasts.cshtml hands them to toast.js.
/// </summary>
public static class ToastExtensions
{
    private const string Key = "Toasts";

    // camelCase properties and enum values ("success"), matching toast.show()'s options.
    // The default encoder also escapes < and >, so the JSON is safe to write inside a <script> tag.
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static void AddToast(
        this ITempDataDictionary tempData,
        ToastVariant variant,
        string message,
        string? title = null,
        string? link = null)
    {
        // Peek keeps toasts already queued in this request (TempData only stores strings, hence the JSON).
        List<Toast> toasts = tempData.Peek(Key) is string json
            ? JsonSerializer.Deserialize<List<Toast>>(json, Json) ?? []
            : [];

        toasts.Add(new Toast(variant, message, title, link));
        tempData[Key] = JsonSerializer.Serialize(toasts, Json);
    }

    /// <summary>Returns the queued toasts as JSON and removes them, so each one shows only once.</summary>
    public static string TakeToastsJson(this ITempDataDictionary tempData) =>
        tempData[Key] as string ?? "[]";
}
