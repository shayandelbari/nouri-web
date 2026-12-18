namespace Nouri.Web.Models.Notifications;

/// <summary>What notifications.js asks for every 30 seconds: the badge number, and the newest unread notifications.</summary>
public sealed record NotificationPollResponse(long Count, IReadOnlyList<NotificationToast> Latest);

/// <summary>
/// A notification as a toast. Title, Message, Variant, Link and Duration are the options of toast.show() in toast.js.
/// CreatedAt lets the browser tell which ones it has already shown.
/// </summary>
public sealed record NotificationToast(
    DateTimeOffset CreatedAt,
    string Title,
    string Message,
    string Variant,
    string? Link,
    int? Duration);
