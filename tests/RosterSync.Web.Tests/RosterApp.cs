using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

// Each test class starts its own copy of the app. Hangfire keeps some of its
// set-up in static fields, so the copies take turns instead of overlapping.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace RosterSync.Web.Tests;

/// <summary>
/// Starts the real app in memory for one test class: the same pages, routing,
/// sign-in and database code, with a throwaway database file, and a schedule
/// that never fires, so a scheduled run cannot change things in the middle of a test.
/// </summary>
public class RosterApp : WebApplicationFactory<Program>
{
    // February 31st: Hangfire's own way of saying "never".
    private const string Never = "0 0 31 2 *";

    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"rostersync-tests-{Guid.NewGuid():N}.db");

    /// <summary>The settings this copy of the app starts with. A subclass can add to them.</summary>
    protected virtual Dictionary<string, string?> Settings()
    {
        return new Dictionary<string, string?>
        {
            ["ConnectionStrings:Roster"] = $"Data Source={_databasePath}",
            ["Sync:Cron"] = Never,
        };
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var settings = Settings();
        foreach (var (key, value) in settings)
        {
            builder.UseSetting(key, value);
        }

        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(settings));
    }

    /// <summary>
    /// A client that behaves like a browser: it keeps cookies. It does not
    /// follow redirects by itself, so a test can see where one points.
    /// </summary>
    public HttpClient Browser()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing)
        {
            return;
        }

        // Let go of the database file, then remove it.
        SqliteConnection.ClearAllPools();
        foreach (var path in new[] { _databasePath, _databasePath + "-shm", _databasePath + "-wal" })
        {
            try
            {
                File.Delete(path);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}

/// <summary>The same app with registration closed in its settings.</summary>
public class ClosedRosterApp : RosterApp
{
    protected override Dictionary<string, string?> Settings()
    {
        var settings = base.Settings();
        settings["SignIn:AllowRegistration"] = "false";
        return settings;
    }
}
