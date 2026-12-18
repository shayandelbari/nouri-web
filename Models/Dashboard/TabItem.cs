namespace Nouri.Web.Models.Dashboard;

/// <summary>
/// One tab of Dashboard/_Tabs. Each tab is a normal link to the same page with another ?tab=, so the address remembers
/// the open tab: it survives a reload, and the back button works. Count shows a number when it's above 0.
/// </summary>
public sealed record TabItem(string Label, string? Url, bool IsCurrent, int Count = 0);
