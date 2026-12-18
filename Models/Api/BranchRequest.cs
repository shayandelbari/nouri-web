namespace Nouri.Web.Models.Api;

/// <summary>
/// Body of POST /api/branches. The address is all the API needs: it looks up the coordinates itself.
/// Mirrors BranchRequest.java.
/// </summary>
public sealed record BranchRequest(
    string Name,
    BranchLocationRequest Location,
    string? Phone,
    IReadOnlyList<WorkingHoursRequest> WorkingHours);

public sealed record BranchLocationRequest(string Address);

/// <summary>One weekly opening. EndTime before StartTime means it closes after midnight.</summary>
public sealed record WorkingHoursRequest(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);
