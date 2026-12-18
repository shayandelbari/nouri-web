namespace Nouri.Web.Models.Api;

/// <summary>
/// Body of POST /api/branches and PUT /api/branches/{id}. The address is all the API needs: it looks up the
/// coordinates itself, and names the branch after its neighbourhood.
/// Mirrors BranchRequest.java.
/// </summary>
public sealed record BranchRequest(
    BranchLocationRequest Location,
    string? Phone,
    IReadOnlyList<WorkingHoursRequest> WorkingHours,
    IReadOnlyList<SpecialHours> SpecialHours);

public sealed record BranchLocationRequest(string Address);

/// <summary>One weekly opening. EndTime before StartTime means it closes after midnight.</summary>
public sealed record WorkingHoursRequest(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);
