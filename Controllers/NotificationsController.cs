using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Models.Notifications;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Controllers;

/// <summary>
/// The bell in the dashboard (Views/Shared/Dashboard/_AccountCard.cshtml and _NotificationPanel.cshtml). Not in an area: every signed-in role has the same one.
/// Only LinkFor depends on the role. Except for Open, these actions are called by wwwroot/js/notifications.js.
/// </summary>
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class NotificationsController(NouriApiClient api, ILogger<NotificationsController> logger) : Controller
{
    private const int PageSize = 20;

    /// <summary>toast.js shows at most 3 toasts at once.</summary>
    private const int MaxToasts = 3;

    /// <summary>The badge number and the newest unread notifications, as JSON. Called every 30 seconds.</summary>
    [HttpGet]
    public async Task<IActionResult> Poll(CancellationToken ct)
    {
        try
        {
            var count = await api.GetUnreadNotificationCountAsync(ct);
            IReadOnlyList<NotificationResponse> latest = count > 0 ? await api.GetNotificationsAsync(MaxToasts, ct: ct) : [];
            return Json(new NotificationPollResponse(count, latest.Where(n => !n.Read).Select(ToToast).ToList()));
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            return Failed(ex, "poll");
        }
    }

    /// <summary>One page of the list, as a piece of HTML that notifications.js puts in the panel.</summary>
    [HttpGet]
    public async Task<IActionResult> List(DateTimeOffset? before, CancellationToken ct)
    {
        try
        {
            var items = await api.GetNotificationsAsync(PageSize, before, ct);
            // A full page means there may be more; a shorter one was the last.
            DateTimeOffset? nextBefore = items.Count == PageSize ? items.Last().CreatedAt : null;
            return PartialView("_List", new NotificationListViewModel(items, nextBefore, IsFirstPage: before is null));
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            return Failed(ex, "list");
        }
    }

    /// <summary>
    /// Clicking a notification: marks it as read and goes to its page. A POST because it changes something.
    /// The user still gets there if marking it fails.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Open(string id, NotificationTargetType? targetType, string? targetId, CancellationToken ct)
    {
        try
        {
            await api.MarkNotificationReadAsync(id, ct);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            logger.LogWarning(ex, "Couldn't mark notification {Id} as read", id);
        }

        var target = targetType is { } type && targetId is not null ? new NotificationTargetResponse(type, targetId) : null;
        return LinkFor(target) is { } link ? LocalRedirect(link) : RedirectToAction("Index", "Home", new { area = "" });
    }

    [HttpPost]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        try
        {
            await api.MarkAllNotificationsReadAsync(ct);
            return NoContent();
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            return Failed(ex, "mark all read");
        }
    }

    // ---------- Helpers ----------

    /// <summary>
    /// The page a notification opens, or null if that page doesn't exist yet (Open then goes to the dashboard).
    /// When a page is added, like the restaurant's reviews, add its line here.
    /// </summary>
    private string? LinkFor(NotificationTargetResponse? target)
    {
        if (User.IsInRole(nameof(UserRole.Restaurant)))
        {
            return target?.Type switch
            {
                NotificationTargetType.Order => Url.Action("Details", "Orders", new { area = "Restaurant", id = target.Id }),
                // Approved, rejected, suspended: the dashboard shows the status and the reason.
                NotificationTargetType.Restaurant => Url.Action("Index", "Home", new { area = "Restaurant" }),
                _ => null
            };
        }

        if (User.IsInRole(nameof(UserRole.Admin)))
        {
            return target?.Type switch
            {
                // Flagged: the approved restaurants, where it can be suspended.
                NotificationTargetType.Restaurant => Url.Action("Index", "Restaurants",
                    new { area = "Admin", status = RestaurantStatus.Approved }),
                _ => null
            };
        }

        return null;
    }

    private NotificationToast ToToast(NotificationResponse notification) => new(
        notification.CreatedAt,
        notification.Title,
        notification.Body,
        VariantOf(notification.Type).ToString().ToLowerInvariant(),
        LinkFor(notification.Target),
        // 0 = stays until it's closed: a restaurant must not miss an order because it looked away.
        Duration: notification.Type == NotificationType.NewOrder ? 0 : null);

    private static ToastVariant VariantOf(NotificationType type) => type switch
    {
        NotificationType.NewOrder or NotificationType.RestaurantApproved => ToastVariant.Success,
        NotificationType.RestaurantRejected or NotificationType.RestaurantSuspended
            or NotificationType.RestaurantFlagged => ToastVariant.Warning,
        _ => ToastVariant.Info
    };

    private static bool IsExpected(Exception ex) => ex is NouriApiException or HttpRequestException;

    /// <summary>Passes a 401 on, so notifications.js stops asking. Anything else is a 503, and it tries again later.</summary>
    private StatusCodeResult Failed(Exception ex, string action)
    {
        logger.LogWarning(ex, "Notifications: {Action} failed", action);
        return StatusCode(ex is NouriApiException { StatusCode: HttpStatusCode.Unauthorized }
            ? StatusCodes.Status401Unauthorized
            : StatusCodes.Status503ServiceUnavailable);
    }
}
