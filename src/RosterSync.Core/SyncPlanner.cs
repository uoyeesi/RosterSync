namespace RosterSync.Core;

public static class SyncPlanner
{
    /// <summary>
    /// Compares the source with the target and returns the changes needed to
    /// bring the target in step. It changes nothing itself.
    /// </summary>
    public static IReadOnlyList<SyncAction> Plan(IEnumerable<Person> source, IEnumerable<Account> target)
    {
        // Accounts with no employee number do not belong to an employee,
        // so they are left out here and the sync never touches them.
        var accounts = new Dictionary<string, Account>();
        foreach (var account in target)
        {
            if (account.EmployeeNumber is not null)
            {
                accounts[account.EmployeeNumber] = account;
            }
        }

        var actions = new List<SyncAction>();

        // Only people the source knows about are considered. An account whose
        // person is missing from the source is left alone: the source may
        // simply have sent an incomplete list.
        foreach (var person in source)
        {
            if (!accounts.TryGetValue(person.EmployeeNumber, out var account))
            {
                if (person.IsActive)
                {
                    actions.Add(new SyncAction(SyncActionKind.Create, person.EmployeeNumber,
                        "Active in the source, with no account in the target."));
                }
                continue;
            }

            if (!person.IsActive)
            {
                if (account.IsEnabled)
                {
                    actions.Add(new SyncAction(SyncActionKind.Deactivate, person.EmployeeNumber,
                        "Marked inactive in the source."));
                }
                continue;
            }

            if (!account.IsEnabled)
            {
                actions.Add(new SyncAction(SyncActionKind.Reactivate, person.EmployeeNumber,
                    "Active in the source, but the account is disabled."));
            }
            else if (account.DisplayName != person.FullName
                || !string.Equals(account.Email, person.Email, StringComparison.OrdinalIgnoreCase))
            {
                actions.Add(new SyncAction(SyncActionKind.Update, person.EmployeeNumber,
                    "The name or email differs from the source."));
            }
        }

        return actions;
    }
}