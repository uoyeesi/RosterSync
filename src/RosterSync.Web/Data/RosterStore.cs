using Microsoft.EntityFrameworkCore;
using RosterSync.Core;
using RosterSync.Web.Models;

namespace RosterSync.Web.Data;

/// <summary>
/// Reads and writes the demo's source, target and run history. The rules
/// themselves live in RosterSync.Core; this class only loads and saves.
/// Every name and address in the starting data is invented.
/// </summary>
public class RosterStore
{
    // One sync at a time, so two runs can never work from the same starting point.
    private static readonly SemaphoreSlim OneAtATime = new(1, 1);

    private readonly RosterDbContext _db;

    public RosterStore(RosterDbContext db)
    {
        _db = db;
    }

    /// <summary>Creates the database on first start and fills it with the demo data.</summary>
    public async Task PrepareAsync()
    {
        await _db.Database.EnsureCreatedAsync();

        // EnsureCreated does nothing to a database file that already exists, so
        // a file made before sign-in was added has no table for the sign-ins.
        // Say so plainly now, instead of failing later on the sign-in page.
        var signInTables = await _db.Database
            .SqlQueryRaw<int>("SELECT COUNT(*) AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name = 'AspNetUsers'")
            .ToListAsync();
        if (signInTables.Single() == 0)
        {
            throw new InvalidOperationException(
                $"The database file {_db.Database.GetDbConnection().DataSource} was made by an older version of RosterSync, " +
                "before sign-in was added. Stop the app, delete that file, and start it again. " +
                "A new one is made with the demo data. Nothing else is lost: the data in it is all invented.");
        }

        if (!await _db.People.AnyAsync())
        {
            AddStartingData();
            await _db.SaveChangesAsync();
        }
    }

    public async Task<List<Person>> GetSourceAsync()
    {
        return await _db.People
            .AsNoTracking()
            .OrderBy(p => p.EmployeeNumber)
            .Select(p => new Person(p.EmployeeNumber, p.FullName, p.Email, p.IsActive))
            .ToListAsync();
    }

    public async Task<List<Account>> GetTargetAsync()
    {
        return await _db.Accounts
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => new Account(a.EmployeeNumber, a.DisplayName, a.Email, a.IsEnabled))
            .ToListAsync();
    }

    /// <summary>The latest runs, newest first.</summary>
    public async Task<List<SyncRun>> GetRunsAsync()
    {
        const int howMany = 20;

        var total = await _db.Runs.CountAsync();
        var rows = await _db.Runs
            .AsNoTracking()
            .Include(r => r.Changes)
            .OrderByDescending(r => r.Id)
            .Take(howMany)
            .ToListAsync();

        // Runs are numbered by their place in the history, starting at 1.
        return rows
            .Select((r, index) => new SyncRun(
                total - index,
                new DateTimeOffset(DateTime.SpecifyKind(r.RanAtUtc, DateTimeKind.Utc)).ToLocalTime(),
                r.TriggeredBy,
                r.Changes
                    .OrderBy(c => c.Id)
                    .Select(c => new SyncAction(c.Kind, c.EmployeeNumber, c.Reason))
                    .ToList(),
                r.StartedBy))
            .ToList();
    }

    /// <summary>
    /// Works out the plan, carries it out and records the run, all in one save.
    /// startedBy is the name of whoever pressed Apply; a scheduled run has none.
    /// </summary>
    public async Task<SyncRun> RunSyncAsync(RunTrigger trigger, string? startedBy = null)
    {
        await OneAtATime.WaitAsync();
        try
        {
            var people = await GetSourceAsync();
            var accountRows = await _db.Accounts.ToListAsync();
            var accounts = accountRows
                .Select(a => new Account(a.EmployeeNumber, a.DisplayName, a.Email, a.IsEnabled))
                .ToList();

            var plan = SyncPlanner.Plan(people, accounts);
            var after = SyncApplier.Apply(plan, people, accounts);

            // Copy the result back onto the rows. Accounts with no employee
            // number are skipped: the sync never touches them.
            var rowsByNumber = accountRows
                .Where(r => r.EmployeeNumber is not null)
                .ToDictionary(r => r.EmployeeNumber!);

            foreach (var account in after)
            {
                if (account.EmployeeNumber is null)
                {
                    continue;
                }

                if (rowsByNumber.TryGetValue(account.EmployeeNumber, out var existing))
                {
                    existing.DisplayName = account.DisplayName;
                    existing.Email = account.Email;
                    existing.IsEnabled = account.IsEnabled;
                }
                else
                {
                    _db.Accounts.Add(new AccountRow
                    {
                        EmployeeNumber = account.EmployeeNumber,
                        DisplayName = account.DisplayName,
                        Email = account.Email,
                        IsEnabled = account.IsEnabled,
                    });
                }
            }

            _db.Runs.Add(new RunRow
            {
                RanAtUtc = DateTime.UtcNow,
                TriggeredBy = trigger,
                StartedBy = startedBy,
                Changes = plan
                    .Select(a => new RunChangeRow { Kind = a.Kind, EmployeeNumber = a.EmployeeNumber, Reason = a.Reason })
                    .ToList(),
            });

            // One save, so the changes and the record of them succeed or fail together.
            await _db.SaveChangesAsync();

            var number = await _db.Runs.CountAsync();
            return new SyncRun(number, DateTimeOffset.Now, trigger, plan, startedBy);
        }
        finally
        {
            OneAtATime.Release();
        }
    }

    /// <summary>Puts the demo back the way it started and clears the history.</summary>
    public async Task ResetAsync()
    {
        await OneAtATime.WaitAsync();
        try
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();

            await _db.Set<RunChangeRow>().ExecuteDeleteAsync();
            await _db.Runs.ExecuteDeleteAsync();
            await _db.Accounts.ExecuteDeleteAsync();
            await _db.People.ExecuteDeleteAsync();

            AddStartingData();
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        finally
        {
            OneAtATime.Release();
        }
    }

    private void AddStartingData()
    {
        _db.People.AddRange(
            new PersonRow { EmployeeNumber = "1001", FullName = "Ada Birch", Email = "ada.birch@example.com", IsActive = true },
            new PersonRow { EmployeeNumber = "1002", FullName = "Ben Maple", Email = "ben.maple@example.com", IsActive = true },
            new PersonRow { EmployeeNumber = "1003", FullName = "Cara Aspen-Reed", Email = "cara.aspen-reed@example.com", IsActive = true },
            new PersonRow { EmployeeNumber = "1004", FullName = "Dev Cedar", Email = "dev.cedar@example.com", IsActive = false },
            new PersonRow { EmployeeNumber = "1005", FullName = "Eli Rowan", Email = "eli.rowan@example.com", IsActive = true },
            new PersonRow { EmployeeNumber = "1006", FullName = "Fay Linden", Email = "fay.linden@example.com", IsActive = false });

        _db.Accounts.AddRange(
            new AccountRow { EmployeeNumber = "1001", DisplayName = "Ada Birch", Email = "ada.birch@example.com", IsEnabled = true },
            new AccountRow { EmployeeNumber = "1003", DisplayName = "Cara Aspen", Email = "cara.aspen@example.com", IsEnabled = true },
            new AccountRow { EmployeeNumber = "1004", DisplayName = "Dev Cedar", Email = "dev.cedar@example.com", IsEnabled = true },
            new AccountRow { EmployeeNumber = "1005", DisplayName = "Eli Rowan", Email = "eli.rowan@example.com", IsEnabled = false },
            new AccountRow { EmployeeNumber = "1006", DisplayName = "Fay Linden", Email = "fay.linden@example.com", IsEnabled = false },
            new AccountRow { EmployeeNumber = "1007", DisplayName = "Gus Alder", Email = "gus.alder@example.com", IsEnabled = true },
            new AccountRow { DisplayName = "Front desk kiosk", Email = "kiosk@example.com", IsEnabled = true });
    }
}