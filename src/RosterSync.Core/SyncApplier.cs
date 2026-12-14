namespace RosterSync.Core;

public static class SyncApplier
{
    /// <summary>
    /// Returns the target as it looks once the plan has been carried out.
    /// The lists passed in are not changed.
    /// </summary>
    public static List<Account> Apply(
        IReadOnlyList<SyncAction> plan,
        IEnumerable<Person> source,
        IEnumerable<Account> target)
    {
        var people = source.ToDictionary(p => p.EmployeeNumber);
        var accounts = target.ToList();

        foreach (var action in plan)
        {
            var person = people[action.EmployeeNumber];
            var index = accounts.FindIndex(a => a.EmployeeNumber == action.EmployeeNumber);

            switch (action.Kind)
            {
                case SyncActionKind.Create:
                    accounts.Add(new Account(person.EmployeeNumber, person.FullName, person.Email, IsEnabled: true));
                    break;

                case SyncActionKind.Update:
                    accounts[index] = accounts[index] with { DisplayName = person.FullName, Email = person.Email };
                    break;

                case SyncActionKind.Deactivate:
                    accounts[index] = accounts[index] with { IsEnabled = false };
                    break;

                // A returning person also gets their current name and email,
                // so one run is enough to bring the account fully in step.
                case SyncActionKind.Reactivate:
                    accounts[index] = accounts[index] with
                    {
                        IsEnabled = true,
                        DisplayName = person.FullName,
                        Email = person.Email,
                    };
                    break;
            }
        }

        return accounts;
    }
}