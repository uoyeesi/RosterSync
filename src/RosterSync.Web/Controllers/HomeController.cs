using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RosterSync.Core;
using RosterSync.Web.Data;
using RosterSync.Web.Models;

namespace RosterSync.Web.Controllers;

// Every page here needs someone signed in. Program.cs sets that for all
// controllers at once, so no page can be left open by forgetting an attribute.
public class HomeController : Controller
{
    private readonly RosterStore _store;

    public HomeController(RosterStore store)
    {
        _store = store;
    }

    // Planned changes: what the sync would change right now. Looking changes nothing.
    public async Task<IActionResult> Index()
    {
        var source = await _store.GetSourceAsync();
        var target = await _store.GetTargetAsync();

        var model = new DashboardViewModel
        {
            Plan = SyncPlanner.Plan(source, target),
            Source = source,
            Target = target,
        };
        return View(model);
    }

    // Carries the plan out. POST only, because it changes things.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply()
    {
        var run = await _store.RunSyncAsync(RunTrigger.Manual, User.Identity?.Name);
        TempData["Notice"] = run.Changes.Count == 1
            ? "1 change applied."
            : $"{run.Changes.Count} changes applied.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reset()
    {
        await _store.ResetAsync();
        TempData["Notice"] = "The demo data is back to how it started.";
        return RedirectToAction(nameof(Index));
    }

    // The source: the people the sync reads.
    public async Task<IActionResult> People()
    {
        return View(await _store.GetSourceAsync());
    }

    // The target: the accounts the sync keeps in step.
    public async Task<IActionResult> Accounts()
    {
        return View(await _store.GetTargetAsync());
    }

    public async Task<IActionResult> Runs()
    {
        return View(await _store.GetRunsAsync());
    }

    public IActionResult Rules()
    {
        return View();
    }

    // Open to everyone, so an error is explained even to someone not signed in.
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}