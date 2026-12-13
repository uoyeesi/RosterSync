using RosterSync.Core;

namespace RosterSync.Web.Models;

public class DashboardViewModel
{
    public required IReadOnlyList<SyncAction> Plan { get; init; }
    public required IReadOnlyList<Person> Source { get; init; }
    public required IReadOnlyList<Account> Target { get; init; }
}