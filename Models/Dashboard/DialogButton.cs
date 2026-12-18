namespace Nouri.Web.Models.Dashboard;

/// <summary>
/// A button in the page header that opens a popup of the page: ViewData["DialogButton"] = new DialogButton(...).
/// DialogId is the id of an element with "popover" and the .dialog class. For actions that can't be undone, so the label is red.
/// </summary>
public sealed record DialogButton(string Label, string DialogId);
