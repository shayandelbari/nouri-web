using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>/Admin/FoodTags: the tags restaurants put on their food items, like Vegan.</summary>
public sealed class FoodTagsController(NouriApiClient api, ILogger<FoodTagsController> logger)
    : NamedListControllerBase(logger)
{
    protected override NamedListText Text { get; } = new(
        Title: "Food tags",
        Description: "Restaurants put these on their food items, like Vegan. One that a food item uses can't be turned off.",
        Singular: "Food tag",
        Plural: "food tags");

    protected override async Task<IEnumerable<NamedItem>> GetAllAsync(CancellationToken ct) =>
        (await api.GetAllFoodTagsAsync(ct)).Select(ToItem);

    protected override async Task<NamedItem> CreateAsync(string name, CancellationToken ct) =>
        ToItem(await api.CreateFoodTagAsync(name, ct));

    protected override async Task<NamedItem> RenameAsync(string id, string name, CancellationToken ct) =>
        ToItem(await api.RenameFoodTagAsync(id, name, ct));

    protected override async Task<NamedItem> SetActiveAsync(string id, bool active, CancellationToken ct) =>
        ToItem(await api.SetFoodTagActiveAsync(id, active, ct));

    private static NamedItem ToItem(FoodTagResponse tag) => new(tag.Id, tag.Name, tag.Active);
}
