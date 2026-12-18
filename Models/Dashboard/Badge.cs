namespace Nouri.Web.Models.Dashboard;

/// <summary>
/// A small status label. Pages can also show one in the header, after the title: ViewData["Badge"] = new Badge(...).
/// </summary>
public sealed record Badge(string Text, BadgeTone Tone);

public enum BadgeTone
{
    Positive,
    Neutral,
    Warning,
    Negative
}
