using System.Globalization;

namespace Nouri.Web.Infrastructure;

/// <summary>
/// The API sends and expects moments in UTC, but people read and type Montreal time, wherever the server runs.
/// </summary>
public static class MontrealTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");

    public static DateTime Now => FromUtc(DateTimeOffset.UtcNow);

    public static DateTime FromUtc(DateTimeOffset moment) => TimeZoneInfo.ConvertTime(moment, Zone).DateTime;

    public static DateTime ToUtc(DateTime montreal)
    {
        // One hour in March doesn't exist, when the clocks jump forward.
        var existing = Zone.IsInvalidTime(montreal) ? montreal.AddHours(1) : montreal;
        return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(existing, DateTimeKind.Unspecified), Zone);
    }

    /// <summary>"17:00" if it's today, "Sat 17:00" if it's another day.</summary>
    public static string Describe(DateTimeOffset moment)
    {
        var local = FromUtc(moment);
        return local.ToString(local.Date == Now.Date ? "HH:mm" : "ddd HH:mm", CultureInfo.InvariantCulture);
    }

    /// <summary>"Dec 18, 17:00", for moments that can be long ago.</summary>
    public static string Date(DateTimeOffset moment) => FromUtc(moment).ToString("MMM d, HH:mm", CultureInfo.InvariantCulture);

    /// <summary>"Dec 18, 2026", when the time doesn't matter.</summary>
    public static string Day(DateTimeOffset moment) => FromUtc(moment).ToString("MMM d, yyyy", CultureInfo.InvariantCulture);
}
