using Nouri.Web.Models.Api;

namespace Nouri.Web.Models.Notifications;

/// <summary>One page of the list inside the bell. NextBefore is null when there's nothing older to load.</summary>
public sealed record NotificationListViewModel(
    IReadOnlyList<NotificationResponse> Items,
    DateTimeOffset? NextBefore,
    bool IsFirstPage);
