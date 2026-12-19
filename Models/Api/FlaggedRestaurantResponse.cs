namespace Nouri.Web.Models.Api;

/// <summary>
/// Admin: an approved restaurant with open reports from more than 3 different clients, so it needs a decision.
/// Mirrors FlaggedRestaurantResponse.java.
/// </summary>
public sealed record FlaggedRestaurantResponse(
    string RestaurantId,
    string RestaurantName,
    int ReportCount,
    IReadOnlyList<ReportSummary> Reports);

/// <summary>One of a flagged restaurant's open reports. Mirrors FlaggedRestaurantResponse.ReportSummary.</summary>
public sealed record ReportSummary(ReportType Category, string? Description, DateOnly? ReportedOn);
