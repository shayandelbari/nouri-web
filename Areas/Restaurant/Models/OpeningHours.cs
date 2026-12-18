using System.Globalization;
using System.Text.Json;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>Questions about a branch's opening hours, all in Montreal time.</summary>
public static class OpeningHours
{
    public static DayOfWeek Today => MontrealTime.Now.DayOfWeek;

    /// <summary>"09:00 – 17:00", or "Closed" when the branch has no hours that day.</summary>
    public static string HoursOn(this BranchResponse branch, DayOfWeek day)
    {
        var openings = branch.WorkingHours
            .Where(hours => hours.DayOfWeek == day)
            .Select(hours => $"{hours.StartTime} – {hours.EndTime}")
            .ToList();
        return openings.Count == 0 ? "Closed" : string.Join(", ", openings);
    }

    /// <summary>The week's hours as JSON, for posting-form.js. Day 0 is Sunday, the same in C# and in JavaScript.</summary>
    public static string HoursJson(this BranchResponse branch) => JsonSerializer.Serialize(
        branch.WorkingHours.Select(hours => new { day = (int)hours.DayOfWeek, opens = hours.StartTime, closes = hours.EndTime }));

    /// <summary>When the branch closes next, at least half an hour from now. Without opening hours, three hours from now.</summary>
    public static DateTime NextClosing(this BranchResponse branch)
    {
        var earliest = MontrealTime.Now.AddMinutes(30);

        // From yesterday, because it can still be open after midnight.
        for (var date = earliest.Date.AddDays(-1); date <= earliest.Date.AddDays(7); date = date.AddDays(1))
        {
            var closing = branch.WorkingHours
                .Where(hours => hours.DayOfWeek == date.DayOfWeek)
                .Select(hours => ClosingOn(date, hours))
                .Where(closes => closes >= earliest)
                .Order()
                .FirstOrDefault();
            if (closing != default)
            {
                return closing;
            }
        }

        var later = MontrealTime.Now.AddHours(3);
        return later.Date.AddHours(later.Hour);
    }

    /// <summary>Closing before opening means after midnight, so the next day.</summary>
    private static DateTime ClosingOn(DateTime date, WorkingHoursResponse hours)
    {
        var opens = TimeOnly.Parse(hours.StartTime, CultureInfo.InvariantCulture);
        var closes = TimeOnly.Parse(hours.EndTime, CultureInfo.InvariantCulture);
        return date.Add(closes.ToTimeSpan()).AddDays(closes <= opens ? 1 : 0);
    }
}
