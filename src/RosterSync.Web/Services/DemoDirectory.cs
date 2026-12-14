using RosterSync.Core;
using RosterSync.Web.Models;

namespace RosterSync.Web.Services;

/// <summary>
/// A made-up source and target, held in memory, so the app runs with nothing
/// else installed. Every name and address here is invented.
/// </summary>
public class DemoDirectory
{
    private readonly object _gate = new();
    private readonly List<SyncRun> _runs = [];
    private List<Account> _target = StartingTarget();

    public IReadOnlyList<Person> Source { get; } =
    [
        new("1001", "Ada Birch", "ada.birch@example.com", IsActive: true),
        new("1002", "Ben Maple", "ben.maple@example.com", IsActive: true),
        new("1003", "Cara Aspen-Reed", "cara.aspen-reed@example.com", IsActive: true),
        new("1004", "Dev Cedar", "dev.cedar@example.com", IsActive: false),
        new("1005", "Eli Rowan", "eli.rowan@example.com", IsActive: true),
        new("1006", "Fay Linden", "fay.linden@example.com", IsActive: false),
    ];

    public IReadOnlyList<Account> Target
    {
        get
        {
            lock (_gate)
            {
                return _target;
            }
        }
    }

    public IReadOnlyList<SyncRun> Runs
    {
        get
        {
            lock (_gate)
            {
                return _runs.ToList();
            }
        }
    }

    /// <summary>Plans and applies in one step, and records what was done.</summary>
    public SyncRun RunSync()
    {
        lock (_gate)
        {
            var plan = SyncPlanner.Plan(Source, _target);
            _target = SyncApplier.Apply(plan, Source, _target);

            var run = new SyncRun(_runs.Count + 1, DateTimeOffset.Now, plan);
            _runs.Add(run);
            return run;
        }
    }

    /// <summary>Puts the target back the way it started and clears the history.</summary>
    public void Reset()
    {
        lock (_gate)
        {
            _target = StartingTarget();
            _runs.Clear();
        }
    }

    private static List<Account> StartingTarget() =>
    [
        new("1001", "Ada Birch", "ada.birch@example.com", IsEnabled: true),
        new("1003", "Cara Aspen", "cara.aspen@example.com", IsEnabled: true),
        new("1004", "Dev Cedar", "dev.cedar@example.com", IsEnabled: true),
        new("1005", "Eli Rowan", "eli.rowan@example.com", IsEnabled: false),
        new("1006", "Fay Linden", "fay.linden@example.com", IsEnabled: false),
        new("1007", "Gus Alder", "gus.alder@example.com", IsEnabled: true),
        new(null, "Front desk kiosk", "kiosk@example.com", IsEnabled: true),
    ];
}