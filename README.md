# RosterSync

[![Build and test](https://github.com/uoyeesi/RosterSync/actions/workflows/ci.yml/badge.svg)](https://github.com/uoyeesi/RosterSync/actions/workflows/ci.yml)

A small ASP.NET Core app that keeps a list of accounts in step with a list of people, and shows its work before it changes anything.

This is a demonstration project. The people, the accounts and both "systems" are made up, and one button puts the data back to how it started.

## What it does

There is a **source** (a list of people, each marked active or inactive) and a **target** (a list of accounts). The app compares the two and works out a plan:

- **Create** an account for an active person who has none.
- **Update** an account whose name or email differs from the source.
- **Deactivate** an account when the source marks its person inactive.
- **Reactivate** a disabled account when its person is active again.

The plan is shown first, as a dry run. Nothing changes until the plan is applied, either with the Apply button or by the schedule, which runs every five minutes. Every run is recorded with what it changed and what started it.

Only someone signed in can see the plan or apply it. Register with a name and a password, and the run history records who pressed Apply. The schedule needs no one.

## Decisions worth pointing out

- **Plan first, then apply.** `SyncPlanner.Plan` only compares and returns a list of changes. It changes nothing, so a dry run is the same code as the real run, minus the last step.
- **Missing is not the same as inactive.** An account is turned off only when the source says its person is inactive. A person who is simply missing from the source is left alone, because a missing record may only mean the source sent an incomplete list.
- **Some accounts are not the sync's to manage.** Accounts with no employee number do not belong to an employee. The sync never touches them.
- **Running it twice is safe.** After a plan is applied, planning again finds nothing to do. A test checks this.
- **One save per run.** The changes to the accounts and the record of the run are saved together, so they succeed or fail together.
- **One run at a time.** A manual run and a scheduled run cannot overlap.
- **Sign-in through ASP.NET Core Identity.** Identity stores passwords as slow hashes and counts wrong tries. `AccountController` and its views are written for this app, so the sign-in pages look like the rest of it and the code can be read in one place.
- **Every page is closed unless it says otherwise.** `Program.cs` requires a signed-in user for all controllers at once. Only signing in, registering and the error page are marked `[AllowAnonymous]`, so a new page cannot be left open by forgetting an attribute.
- **The same answer for a wrong name and a wrong password.** And signing in with a name that has no sign-in still checks the password against a made-up one, so the time taken does not give away which names exist.
- **Five wrong passwords lock a sign-in for 15 minutes.** Even the right password is refused until then.
- **Signing out is a form, not a link.** A link could be followed by another site's page; a form carries the anti-forgery token, as every form here does.
- **The Hangfire dashboard is behind the sign-in too.** It can start the sync, so `SignedInOnly` replaces Hangfire's default, which lets in anyone using the same computer.

## Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download). Nothing else has to be installed; the database is a SQLite file created on first start.

```
git clone https://github.com/uoyeesi/RosterSync.git
cd RosterSync
dotnet run --project src/RosterSync.Web
```

Open the address it prints, for example `http://localhost:5000`, and register. Registering signs you in.

If you ran a version from before sign-in was added, delete `src/RosterSync.Web/rostersync.db` first. The database is made when the app starts, and an old file has no table for the sign-ins. The app stops with a message saying so if you forget. The data in it is all invented, and a new file starts with the demo data again.

Once you are signed in, Hangfire's dashboard is at `/hangfire`. Use **Recurring Jobs** and **Trigger now** to run the scheduled sync without waiting.

## Settings

In `src/RosterSync.Web/appsettings.json`:

| Setting | What it does |
| --- | --- |
| `SignIn:AllowRegistration` | `true` (the default) lets anyone who can reach the app register. Set it to `false` to stop new sign-ins. The first sign-in can always be made, so a new copy of the app is never locked to everyone. |
| `Sync:Cron` | How often the scheduled sync runs, as a cron expression. Every five minutes if it is not set. |

## Tests

```
dotnet test
```

There are two sets. The first covers the planner and the applier: each rule, the cases where nothing should happen, and that applying a plan leaves nothing to do. The second starts the whole app in memory, on a throwaway database, and uses it the way a browser would: it checks that every page sends a visitor to sign in, registers and signs in, locks a sign-in after five wrong tries, and checks that the run history names who pressed Apply. Both run on every push.

## How it is put together

| Folder | What it is |
| --- | --- |
| `src/RosterSync.Core` | The rules. Plain C# with no dependencies: `SyncPlanner` and `SyncApplier`. |
| `src/RosterSync.Web` | The ASP.NET Core MVC site, the database (Entity Framework Core with SQLite) and the scheduled job (Hangfire). |
| `tests/RosterSync.Core.Tests` | xUnit tests for the rules. |
| `tests/RosterSync.Web.Tests` | xUnit tests that run the pages, sign-in included. |

The web project loads rows, hands them to the same tested code in `RosterSync.Core`, and saves the result. The rules live in one place.

## Limits of this demo

- The database is created at startup rather than through migrations. That suits a demo that resets; a real system would use migrations. It also means a change to the tables needs a fresh database file, as sign-in did.
- Hangfire keeps its own bookkeeping in memory, so its job history is lost on restart. The app's run history is kept in the database.
- Everyone signed in can do everything. There are no roles, so anyone who registers can apply the plan or reset the data.
- There is no password reset. The app keeps no email address, so it has no way to check who is asking. A forgotten password means a new sign-in.
- The lock after five wrong tries is per name. Someone who knows a name can keep it locked by guessing wrong on purpose.
- It is not meant to be put on the internet as it is. That would need HTTPS, a real database server, and registration closed or limited.
- The source and the target are two tables in one database. In a real integration they would be two systems, reached through their APIs.

## License

MIT. See [LICENSE](LICENSE).

Built by [Kevin Sokoli](https://uoyeesi.github.io).