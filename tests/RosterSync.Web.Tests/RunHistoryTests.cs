using Microsoft.Extensions.DependencyInjection;
using RosterSync.Web.Data;
using RosterSync.Web.Models;

namespace RosterSync.Web.Tests;

/// <summary>Who started each run, and that the demo's Reset button leaves the sign-ins alone.</summary>
public class RunHistoryTests : IClassFixture<RosterApp>
{
    private readonly RosterApp _app;

    public RunHistoryTests(RosterApp app)
    {
        _app = app;
    }

    [Fact]
    public async Task The_run_history_says_who_pressed_Apply()
    {
        var browser = _app.Browser();
        var name = Pages.NewName();
        await browser.Register(name);

        var response = await browser.PostForm("/", "/Home/Apply");

        Assert.Equal("/", Pages.Where(response).AbsolutePath);
        Assert.Contains($"from the Apply button, by {name}", await browser.GetStringAsync("/Home/Runs"));
    }

    [Fact]
    public async Task A_scheduled_run_needs_no_one_and_says_it_was_the_schedule()
    {
        using (var scope = _app.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<RosterStore>().RunSyncAsync(RunTrigger.Scheduled);
        }

        var browser = _app.Browser();
        await browser.Register(Pages.NewName());
        Assert.Contains("by the schedule", await browser.GetStringAsync("/Home/Runs"));
    }

    [Fact]
    public async Task Resetting_the_demo_data_keeps_the_sign_ins()
    {
        var browser = _app.Browser();
        var name = Pages.NewName();
        await browser.Register(name);
        await browser.PostForm("/", "/Home/Apply");

        await browser.PostForm("/Home/Rules", "/Home/Reset");

        var later = _app.Browser();
        Assert.Equal("/", Pages.Where(await later.SignIn(name)).AbsolutePath);
        Assert.Contains("Apply 4 changes", await later.GetStringAsync("/"));
    }
}
