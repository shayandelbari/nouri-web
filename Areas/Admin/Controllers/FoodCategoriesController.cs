using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Models.Api;
using Nouri.Web.Services.NouriApi;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>/Admin/FoodCategories: the categories restaurants sort their food items into, like Desserts.</summary>
public sealed class FoodCategoriesController(NouriApiClient api, ILogger<FoodCategoriesController> logger)
    : NamedListControllerBase(logger)
{
    protected override NamedListText Text { get; } = new(
        Title: "Food categories",
        Description: "Restaurants sort their food items into these, like Desserts. One that a food item uses can't be turned off.",
        Singular: "Food category",
        Plural: "food categories");

    protected override async Task<IEnumerable<NamedItem>> GetAllAsync(CancellationToken ct) =>
        (await api.GetAllFoodCategoriesAsync(ct)).Select(ToItem);

    protected override async Task<NamedItem> CreateAsync(string name, CancellationToken ct) =>
        ToItem(await api.CreateFoodCategoryAsync(name, ct));

    protected override async Task<NamedItem> RenameAsync(string id, string name, CancellationToken ct) =>
        ToItem(await api.RenameFoodCategoryAsync(id, name, ct));

    protected override async Task<NamedItem> SetActiveAsync(string id, bool active, CancellationToken ct) =>
        ToItem(await api.SetFoodCategoryActiveAsync(id, active, ct));

    private static NamedItem ToItem(FoodCategoryResponse category) => new(category.Id, category.Name, category.Active);
}
