namespace Nouri.Web.Models.Dashboard;

/// <summary>
/// Who is signed in, for the card at the bottom of the sidebar. MenuItems are the links in the menu it opens
/// (Log out is always there). Each area fills this in, in its _SidebarAccount partial.
/// </summary>
public sealed record AccountCard(string Name, string Email, string? AvatarUrl, IReadOnlyList<NavItem> MenuItems);
