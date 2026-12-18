using System.ComponentModel.DataAnnotations;

namespace Nouri.Web.Areas.Restaurant.Models;

/// <summary>The branch form.</summary>
public sealed class BranchViewModel
{
    [Required(ErrorMessage = "Enter a name for this branch.")]
    [StringLength(100, ErrorMessage = "Use 100 characters or fewer.")]
    [Display(Name = "Branch name")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Enter the branch's address.")]
    [StringLength(200, ErrorMessage = "Use 200 characters or fewer.")]
    public string Address { get; set; } = "";

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [Display(Name = "Phone (optional)")]
    public string? Phone { get; set; }

    /// <summary>One entry per day of the week, Monday first.</summary>
    public List<DayHoursViewModel> Hours { get; set; } = [];

    /// <summary>An empty form, with common opening hours already filled in.</summary>
    public static BranchViewModel Blank() => new()
    {
        Hours = Week.Select(day => new DayHoursViewModel
        {
            Day = day,
            IsOpen = day is not (DayOfWeek.Saturday or DayOfWeek.Sunday),
            Opens = new TimeOnly(9, 0),
            Closes = new TimeOnly(17, 0)
        }).ToList()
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
    public TimeOnly? Opens { get; set; }
    public TimeOnly? Closes { get; set; }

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
            yield return new ValidationResult("Enter both times, or untick this day.", [nameof(Opens)]);
        }
        else if (Opens == Closes)
        {
            yield return new ValidationResult("The two times can't be the same.", [nameof(Opens)]);
        }
    }
}
