using System;
using System.Collections.Generic;
using System.Text;

namespace RosterSync.Core;

public static class SyncPlanner
{
    /// <summary>
    /// Compares the source with the target and returns the changes needed to
    /// bring the target in step. It changes nothing itself.
    /// </summary>
    public static IReadOnlyList<SyncAction> Plan(IEnumerable<Person> source, IEnumerable<Account> target)
    {
        throw new NotImplementedException();
    }
}
