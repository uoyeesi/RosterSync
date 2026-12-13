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