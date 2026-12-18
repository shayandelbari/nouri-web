namespace Nouri.Web.Models.Dashboard;

/// <summary>A small square picture, or the name's first letter when there's no picture.</summary>
public sealed record Avatar(string Name, string? Url);
