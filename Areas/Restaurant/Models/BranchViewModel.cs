using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Nouri.Web.Models.Api;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>The branch form, for adding and editing. There's no name: the API names a branch after its neighbourhood.</summary>
public sealed class BranchViewModel
{
    [Required(ErrorMessage = "Enter the branch's address.")]
    [StringLength(200, ErrorMessage = "The address must be 200 characters or fewer.")]
    public string Address { get; set; } = "";

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [Display(Name = "Phone (optional)")]
    public string? Phone { get; set; }

    /// <summary>One entry per day of the week, Monday first.</summary>
    public List<DayHoursViewModel> Hours { get; set; } = [];

    /// <summary>An empty form, with common opening hours already filled in.</summary>
    public static BranchViewModel Blank() => new()
    {
        Hours = Week
            .Select(day => new DayHoursViewModel { Day = day, IsOpen = day is not (DayOfWeek.Saturday or DayOfWeek.Sunday) })
            .ToList()
    };

    /// <summary>The form filled in with a branch, to edit it.</summary>
    public static BranchViewModel From(BranchResponse branch) => new()
    {
        Address = branch.Location.Address,
        Phone = branch.Phone,
        Hours = Week.Select(day => ToDay(day, branch.WorkingHours.FirstOrDefault(hours => hours.DayOfWeek == day))).ToList()
    };

    /// <summary>A day without hours is closed, but keeps the usual times ready for when it's ticked.</summary>
    private static DayHoursViewModel ToDay(DayOfWeek day, WorkingHoursResponse? hours) => hours is null
        ? new DayHoursViewModel { Day = day }
        : new DayHoursViewModel
        {
            Day = day,
            IsOpen = true,
            Opens = TimeOnly.Parse(hours.StartTime, CultureInfo.InvariantCulture),
            Closes = TimeOnly.Parse(hours.EndTime, CultureInfo.InvariantCulture)
        };

    /// <summary>.NET's own DayOfWeek starts on Sunday.</summary>
    public static readonly DayOfWeek[] Week =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    ];
}

/// <summary>One day's row in the form. The times only count when IsOpen is ticked.</summary>
public sealed class DayHoursViewModel : IValidatableObject
{
    public DayOfWeek Day { get; set; }
    public bool IsOpen { get; set; }
    public TimeOnly? Opens { get; set; } = new TimeOnly(9, 0);
    public TimeOnly? Closes { get; set; } = new TimeOnly(17, 0);

    /// <summary>
    /// A rule that involves several fields, which [Required] can't express. ASP.NET runs it when the form is posted.
    /// Closing before opening is allowed: it means after midnight.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!IsOpen)
        {
            yield break;
        }

        if (Opens is null || Closes is null)
        {
            yield return new ValidationResult($"{Day}: enter both times, or untick it.", [nameof(Opens)]);
        }
        else if (Opens == Closes)
        {
            yield return new ValidationResult($"{Day}: the two times can't be the same.", [nameof(Opens)]);
        }
    }
}
