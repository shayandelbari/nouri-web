namespace Nouri.Web.Models.Dashboard;

/// <summary>What a list page shows when there's nothing in it yet, with the button that fixes that.</summary>
public sealed record EmptyState(string Icon, string Title, string Text, NavItem Action);
