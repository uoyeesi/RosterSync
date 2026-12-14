# RosterSync

A small ASP.NET Core app that keeps a list of accounts in step with a list of people, and shows its work before it changes anything.

This is a demonstration project. The people, the accounts and both "systems" are made up, and one button puts the data back to how it started.

## What it does

There is a **source** (a list of people, each marked active or inactive) and a **target** (a list of accounts). The app compares the two and works out a plan:

- **Create** an account for an active person who has none.
- **Update** an account whose name or email differs from the source.
- **Deactivate** an account when the source marks its person inactive.
- **Reactivate** a disabled account when its person is active again.

The plan is shown first, as a dry run. Nothing changes until the plan is applied, either with the Apply button or by the schedule, which runs every five minutes. Every run is recorded with what it changed and what started it.

## Decisions worth pointing out

- **Plan first, then apply.** `SyncPlanner.Plan` only compares and returns a list of changes. It changes nothing, so a dry run is the same code as the real run, minus the last step.
- **Missing is not the same as inactive.** An account is turned off only when the source says its person is inactive. A person who is simply missing from the source is left alone, because a missing record may only mean the source sent an incomplete list.
- **Some accounts are not the sync's to manage.** Accounts with no employee number do not belong to an employee. The sync never touches them.
- **Running it twice is safe.** After a plan is applied, planning again finds nothing to do. A test checks this.
- **One save per run.** The changes to the accounts and the record of the run are saved together, so they succeed or fail together.
- **One run at a time.** A manual run and a scheduled run cannot overlap.

## Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download). Nothing else has to be installed; the database is a SQLite file created on first start.

```
git clone https://github.com/uoyeesi/RosterSync.git
cd RosterSync
dotnet run --project src/RosterSync.Web
```

Open the address it prints, for example `http://localhost:5000`.

While it runs on your own computer, Hangfire's dashboard is at `/hangfire`. Use **Recurring Jobs** and **Trigger now** to run the scheduled sync without waiting.

## Tests

```
dotnet test
```

The tests cover the planner and the applier: each rule, the cases where nothing should happen, and that applying a plan leaves nothing to do.

## How it is put together

| Folder | What it is |
| --- | --- |
| `src/RosterSync.Core` | The rules. Plain C# with no dependencies: `SyncPlanner` and `SyncApplier`. |
| `src/RosterSync.Web` | The ASP.NET Core MVC site, the database (Entity Framework Core with SQLite) and the scheduled job (Hangfire). |
| `tests/RosterSync.Core.Tests` | xUnit tests for the rules. |

The web project loads rows, hands them to the same tested code in `RosterSync.Core`, and saves the result. The rules live in one place.

## Limits of this demo

- The database is created at startup rather than through migrations. That suits a demo that resets; a real system would use migrations.
- Hangfire keeps its own bookkeeping in memory, so its job history is lost on restart. The app's run history is kept in the database.
- There is no sign-in. Anyone who can reach the app can apply the plan or reset the data, so it is not meant to be put on the internet as it is.
- The source and the target are two tables in one database. In a real integration they would be two systems, reached through their APIs.

## License

MIT. See [LICENSE](LICENSE).

Built by [Kevin Sokoli](https://uoyeesi.github.io).