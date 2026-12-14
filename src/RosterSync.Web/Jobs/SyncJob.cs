using RosterSync.Web.Data;
using RosterSync.Web.Models;

namespace RosterSync.Web.Jobs;

/// <summary>The scheduled sync. Hangfire creates this and calls RunAsync on the schedule.</summary>
public class SyncJob
{
    private readonly RosterStore _store;
    private readonly ILogger<SyncJob> _logger;

    public SyncJob(RosterStore store, ILogger<SyncJob> logger)
    {
        _store = store;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        var run = await _store.RunSyncAsync(RunTrigger.Scheduled);
        _logger.LogInformation("Scheduled sync finished with {Count} changes.", run.Changes.Count);
    }
}