namespace Nouri.Web.Models.Dashboard;

/// <summary>The title above a list on a page, with an optional button. IsMain gives the button the page's main color.</summary>
public sealed record SectionHeader(string Title, NavItem? Action = null, bool IsMain = false);
