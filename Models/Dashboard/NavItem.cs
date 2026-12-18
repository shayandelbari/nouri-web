namespace Nouri.Web.Models.Dashboard;

/// <summary>A link in the sidebar or in the account menu. Icon is a name from Views/Shared/_Icon.cshtml.</summary>
public sealed record NavItem(string Label, string Icon, string? Url, bool IsCurrent = false);
