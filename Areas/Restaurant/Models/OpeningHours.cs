using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>Opening hours as text, for the branch's card and page.</summary>
public static class OpeningHours
{
    private static readonly TimeZoneInfo Montreal = TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");

    /// <summary>Today in Montreal, wherever the server runs.</summary>
    public static DayOfWeek Today => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, Montreal).DayOfWeek;

    /// <summary>"09:00 – 17:00", or "Closed" when the branch has no hours that day.</summary>
    public static string HoursOn(this BranchResponse branch, DayOfWeek day)
    {
        var openings = branch.WorkingHours
            .Where(hours => hours.DayOfWeek == day)
            .Select(hours => $"{hours.StartTime} – {hours.EndTime}")
            .ToList();
        return openings.Count == 0 ? "Closed" : string.Join(", ", openings);
    }
}
