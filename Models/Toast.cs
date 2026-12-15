namespace Nouri.Web.Models;

/// <summary>
/// A toast queued by a controller with TempData.AddToast(...). Property names match the options
/// of toast.show() in wwwroot/js/toast.js, which displays it.
/// </summary>
public sealed record Toast(ToastVariant Variant, string Message, string? Title = null, string? Link = null);

/// <summary>Sets the toast's accent color and how long it stays. Sent to the browser as "info", "success"...</summary>
public enum ToastVariant
{
    Info,
    Success,
    Warning,
    Error
}
