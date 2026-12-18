namespace Nouri.Web.Models.Dashboard;

/// <summary>
/// A link in the sidebar or in the account menu. Icon is a name from Views/Shared/_Icon.cshtml.
/// In the sidebar it can be null: the label's first letter is shown, which tells similar items (like branches)
/// apart when the sidebar is collapsed.
/// </summary>
public sealed record NavItem(string Label, string? Icon, string? Url, bool IsCurrent = false);
