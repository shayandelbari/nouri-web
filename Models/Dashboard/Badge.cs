namespace Nouri.Web.Models.Dashboard;

/// <summary>
/// A small status label. Pages can also show one in the header's top right corner: ViewData["Badge"] = new Badge(...).
/// </summary>
public sealed record Badge(string Text, BadgeTone Tone);

public enum BadgeTone
{
    Positive,
    Neutral,
    Warning,
    Negative
}
