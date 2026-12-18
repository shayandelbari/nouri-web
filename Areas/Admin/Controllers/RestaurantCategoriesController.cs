using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>/Admin/RestaurantCategories: the categories a restaurant picks during onboarding, like Bakery.</summary>
public sealed class RestaurantCategoriesController(NouriApiClient api, ILogger<RestaurantCategoriesController> logger)
    : NamedListControllerBase(logger)
{
    protected override NamedListText Text { get; } = new(
        Title: "Restaurant categories",
        Description: "Restaurants pick one of these when they set up their profile, like Bakery. One that a restaurant uses can't be turned off.",
        Singular: "Restaurant category",
        Plural: "restaurant categories");

    protected override async Task<IEnumerable<NamedItem>> GetAllAsync(CancellationToken ct) =>
        (await api.GetAllRestaurantCategoriesAsync(ct)).Select(ToItem);

    protected override async Task<NamedItem> CreateAsync(string name, CancellationToken ct) =>
        ToItem(await api.CreateRestaurantCategoryAsync(name, ct));

    protected override async Task<NamedItem> RenameAsync(string id, string name, CancellationToken ct) =>
        ToItem(await api.RenameRestaurantCategoryAsync(id, name, ct));

    protected override async Task<NamedItem> SetActiveAsync(string id, bool active, CancellationToken ct) =>
        ToItem(await api.SetRestaurantCategoryActiveAsync(id, active, ct));

    private static NamedItem ToItem(RestaurantCategoryResponse category) => new(category.Id, category.Name, category.Active);
}
