using System.Net;

namespace RosterSync.Web.Tests;

/// <summary>Someone who has not signed in: what they can open, and what they cannot.</summary>
public class VisitorTests : IClassFixture<RosterApp>
{
    private readonly RosterApp _app;

    public VisitorTests(RosterApp app)
    {
        _app = app;
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Home/People")]
    [InlineData("/Home/Accounts")]
    [InlineData("/Home/Runs")]
    [InlineData("/Home/Rules")]
    public async Task Every_page_sends_a_visitor_to_sign_in_and_remembers_where_they_were_going(string page)
    {
        var response = await _app.Browser().GetAsync(page);

        var where = Pages.Where(response);
        Assert.Equal("/Account/Login", where.AbsolutePath);
        Assert.Equal("?ReturnUrl=" + page, Uri.UnescapeDataString(where.Query));
    }

    [Fact]
    public async Task A_visitor_cannot_apply_or_reset_and_nothing_changes()
    {
        var visitor = _app.Browser();
        foreach (var action in new[] { "/Home/Apply", "/Home/Reset" })
        {
            var response = await visitor.PostAsync(action, new FormUrlEncodedContent(Array.Empty<KeyValuePair<string, string>>()));

            Assert.Equal("/Account/Login", Pages.Where(response).AbsolutePath);
        }

        var someone = _app.Browser();
        await someone.Register(Pages.NewName());
        Assert.Contains("Apply 4 changes", await someone.GetStringAsync("/"));
        Assert.Contains("No runs yet.", await someone.GetStringAsync("/Home/Runs"));
    }

    [Fact]
    public async Task The_sign_in_and_register_pages_are_open_to_everyone()
    {
        var visitor = _app.Browser();

        var signIn = await visitor.GetAsync("/Account/Login");
        var register = await visitor.GetAsync("/Account/Register");

        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);
        Assert.Contains("autocomplete=\"current-password\"", await signIn.Content.ReadAsStringAsync());
        Assert.Contains("autocomplete=\"new-password\"", await register.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_sign_in_page_shows_no_menu_and_no_data()
    {
        var html = await _app.Browser().GetStringAsync("/Account/Login");

        Assert.DoesNotContain("Planned changes", html);
        Assert.DoesNotContain("Run history", html);
        Assert.DoesNotContain("example.com", html);
    }

    [Fact]
    public async Task The_Hangfire_dashboard_needs_someone_signed_in()
    {
        var visitor = await _app.Browser().GetAsync("/hangfire");
        Assert.True(
            visitor.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden,
            $"A visitor got {(int)visitor.StatusCode} from the dashboard.");

        var someone = _app.Browser();
        await someone.Register(Pages.NewName());
        var dashboard = await someone.GetAsync("/hangfire");
        Assert.True((int)dashboard.StatusCode < 400, $"A signed-in person got {(int)dashboard.StatusCode} from the dashboard.");
    }
}
