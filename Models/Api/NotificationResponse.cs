namespace Nouri.Web.Models.Api;

/// <summary>One entry of the signed-in user's inbox. Mirrors NotificationResponse.java.</summary>
public sealed record NotificationResponse(
    string Id,
    NotificationType Type,
    string Title,
    string Body,
    NotificationTargetResponse? Target,
    bool Read,
    DateTimeOffset CreatedAt);

/// <summary>What a notification points to. NotificationsController turns it into a page of this site.</summary>
public sealed record NotificationTargetResponse(NotificationTargetType Type, string Id);

/// <summary>The badge number. Mirrors UnreadCountResponse.java.</summary>
public sealed record UnreadCountResponse(long Count);

/// <summary>Mirrors Notification.NotificationType in the backend. A type added there must be added here too.</summary>
public enum NotificationType
{
    // To restaurants
    NewOrder,
    NewReview,
    RestaurantApproved,
    RestaurantRejected,
    RestaurantSuspended,
    CategoryRequestAnswered,

    // To clients
    OrderConfirmed,
    OrderCancelled,
    OrderRefunded,
    PickupEndingSoon,
    OrderPickedUp,
    OrderNoShow, // to the restaurant too
    FavoritePosted,

    // To admins
    RestaurantFlagged
}

/// <summary>Mirrors NotificationTarget.TargetType in the backend.</summary>
public enum NotificationTargetType
{
    Order,
    Review,
    Restaurant,
    CategoryRequest,
    Branch
}
