using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Admin.Models;

/// <summary>/Admin/Reports: one tab at a time, with the number of entries on each tab.</summary>
public sealed class ReportListViewModel
{
    public ReportsTab Tab { get; init; }

    /// <summary>Filled in on the Flagged tab.</summary>
    public IReadOnlyList<FlaggedRestaurantResponse> Flagged { get; init; } = [];

    /// <summary>Filled in on the Open and Resolved tabs, newest first.</summary>
    public IReadOnlyList<ReportResponse> Reports { get; init; } = [];

    /// <summary>The number on each tab. Empty if the API couldn't be reached.</summary>
    public IReadOnlyDictionary<ReportsTab, int> Counts { get; init; } = new Dictionary<ReportsTab, int>();

    /// <summary>What each report type is called on the page.</summary>
    public static string NameOf(ReportType type) => type switch
    {
        ReportType.FoodQuality => "Food quality",
        ReportType.FoodSafety => "Food safety",
        ReportType.NoShow => "No-show",
        ReportType.WrongItem => "Wrong item",
        ReportType.Abuse => "Abuse",
        _ => "Other"
    };
}

/// <summary>
/// Flagged: restaurants that need a decision (suspend or not). Open: every report still counting toward a flag.
/// Resolved: reports closed by a suspension.
/// </summary>
public enum ReportsTab
{
    Flagged,
    Open,
    Resolved
}
