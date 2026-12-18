namespace Nouri.Web.Areas.Admin.Models;

/// <summary>
/// One of the lists admins keep (restaurant categories, food categories, food tags), shown by Views/Shared/NamedList.
/// Active items come first.
/// </summary>
public sealed record NamedListViewModel(NamedListText Text, IReadOnlyList<NamedItem> Items);

/// <summary>An entry of one of those lists. They look the same in the API: an id, a name, and on or off.</summary>
public sealed record NamedItem(string Id, string Name, bool Active);

/// <summary>
/// What a list page says. Singular is capitalized ("Food tag"); Plural is lowercase, for use inside sentences ("food tags").
/// </summary>
public sealed record NamedListText(string Title, string Description, string Singular, string Plural);
