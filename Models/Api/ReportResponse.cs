namespace Nouri.Web.Models.Api;

/// <summary>
/// Admin: one report a client filed about an order from a restaurant. Deidentified: nothing says who sent it, and
/// ReportedOn is only the day. RestaurantName is null if the restaurant doesn't exist anymore. Mirrors ReportResponse.java.
/// </summary>
public sealed record ReportResponse(
    string RestaurantId,
    string? RestaurantName,
    string? BranchId,
    ReportType Category,
    string? Description,
    ReportStatus Status,
    DateOnly? ReportedOn);

/// <summary>Mirrors Report.ReportTypes in the backend. NoShow is sent by restaurants, about clients.</summary>
public enum ReportType
{
    FoodQuality,
    FoodSafety,
    NoShow,
    WrongItem,
    Abuse,
    Other
}

/// <summary>Mirrors Report.ReportStatus. Open reports count toward flagging; suspending the restaurant resolves them.</summary>
public enum ReportStatus
{
    Open,
    Resolved
}
