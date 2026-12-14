using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RosterSync.Core;
using RosterSync.Web.Models;
using RosterSync.Web.Services;

namespace RosterSync.Web.Controllers;

public class HomeController : Controller
{
    private readonly DemoDirectory _directory;

    public HomeController(DemoDirectory directory)
    {
        _directory = directory;
    }

    // Planned changes: what the sync would change right now. Looking changes nothing.
    public IActionResult Index()
    {
        var model = new DashboardViewModel
        {
            Plan = SyncPlanner.Plan(_directory.Source, _directory.Target),
            Source = _directory.Source,
            Target = _directory.Target,
        };
        return View(model);
    }

    // Carries the plan out. POST only, because it changes things.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Apply()
    {
        var run = _directory.RunSync();
        TempData["Notice"] = run.Changes.Count == 1
            ? "1 change applied."
            : $"{run.Changes.Count} changes applied.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reset()
    {
        _directory.Reset();
        TempData["Notice"] = "The demo data is back to how it started.";
        return RedirectToAction(nameof(Index));
    }

    // The source: the people the sync reads.
    public IActionResult People()
    {
        return View(_directory.Source);
    }

    // The target: the accounts the sync keeps in step.
    public IActionResult Accounts()
    {
        return View(_directory.Target);
    }

    public IActionResult Runs()
    {
        return View(_directory.Runs);
    }

    public IActionResult Rules()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}