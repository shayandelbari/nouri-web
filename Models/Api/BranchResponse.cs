namespace Nouri.Web.Models.Api;

/// <summary>One of the restaurant's branches. Mirrors BranchResponse.java.</summary>
public sealed record BranchResponse(
    string Id,
    string RestaurantId,
    string Name,
    BranchLocationResponse Location,
    string? Phone,
    BranchStatus Status,
    IReadOnlyList<WorkingHoursResponse> WorkingHours);

/// <summary>The address as Google writes it, which can differ from what was typed.</summary>
public sealed record BranchLocationResponse(string Address);

/// <summary>One weekly opening. The times arrive as text, like "09:00", and are only shown.</summary>
public sealed record WorkingHoursResponse(DayOfWeek DayOfWeek, string StartTime, string EndTime);

/// <summary>Mirrors Branch.BranchStatus in the backend.</summary>
public enum BranchStatus
{
    Open,
    TemporarilyClosed,
    Closed
}
