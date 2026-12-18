using Microsoft.AspNetCore.Mvc;
using Nouri.Web.Areas.Admin.Models;
using Nouri.Web.Infrastructure;
using Nouri.Web.Models;

namespace Nouri.Web.Areas.Admin.Controllers;

/// <summary>
/// The lists admins keep: restaurant categories, food categories and food tags. The API treats all three the same way
/// (list all, add, rename, turn off or on; never delete, since restaurants and food items point at them), so they
/// share these actions and Views/Shared/NamedList.cshtml. Each subclass only says which API calls to make.
/// Every action redirects back to the list with a toast. A refused one (like turning off a category that's in use)
/// shows the API's message.
/// </summary>
public abstract class NamedListControllerBase(ILogger logger) : AdminControllerBase(logger)
{
    protected abstract NamedListText Text { get; }

    protected abstract Task<IEnumerable<NamedItem>> GetAllAsync(CancellationToken ct);
    protected abstract Task<NamedItem> CreateAsync(string name, CancellationToken ct);
    protected abstract Task<NamedItem> RenameAsync(string id, string name, CancellationToken ct);
    protected abstract Task<NamedItem> SetActiveAsync(string id, bool active, CancellationToken ct);

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        IReadOnlyList<NamedItem> items = [];
        try
        {
            items = (await GetAllAsync(ct))
                .OrderByDescending(item => item.Active)
                .ThenBy(item => item.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddError(ex, $"loading {Text.Plural}");
        }

        return View("NamedList", new NamedListViewModel(Text, items));
    }

    [HttpPost]
    public async Task<IActionResult> Create(NameViewModel model, CancellationToken ct)
    {
        if (!ToastIfInvalid())
        {
            await RunAsync(async () =>
            {
                var saved = await CreateAsync(model.Name.Trim(), ct);
                TempData.AddToast(ToastVariant.Success, $"Restaurants can now pick {saved.Name}.", title: $"{Text.Singular} added");
            }, "adding");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Rename(string id, NameViewModel model, CancellationToken ct)
    {
        if (!ToastIfInvalid())
        {
            await RunAsync(async () =>
            {
                var saved = await RenameAsync(id, model.Name.Trim(), ct);
                TempData.AddToast(ToastVariant.Success, $"It's now called {saved.Name}.", title: $"{Text.Singular} renamed");
            }, "renaming");
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Turns an item back on: restaurants can pick it again.</summary>
    [HttpPost]
    public Task<IActionResult> Activate(string id, CancellationToken ct) => SetActiveAndReturnAsync(id, true, ct);

    /// <summary>Turns an item off: restaurants can't pick it anymore. The API refuses while something uses it.</summary>
    [HttpPost]
    public Task<IActionResult> Deactivate(string id, CancellationToken ct) => SetActiveAndReturnAsync(id, false, ct);

    // ---------- Helpers ----------

    private async Task<IActionResult> SetActiveAndReturnAsync(string id, bool active, CancellationToken ct)
    {
        await RunAsync(async () =>
        {
            var saved = await SetActiveAsync(id, active, ct);
            TempData.AddToast(ToastVariant.Success,
                active ? $"Restaurants can pick {saved.Name} again." : $"Restaurants can't pick {saved.Name} anymore.",
                title: active ? $"{Text.Singular} turned on" : $"{Text.Singular} turned off");
        }, active ? "turning on" : "turning off");

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Runs one API call, and turns an expected failure into an error toast.</summary>
    private async Task RunAsync(Func<Task> call, string action)
    {
        try
        {
            await call();
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            AddErrorToast(ex, $"{action} one of the {Text.Plural}");
        }
    }
}
