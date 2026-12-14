using Xunit;

namespace RosterSync.Core.Tests;

public class SyncApplierTests
{
    private static readonly List<Person> Source =
    [
        new("1001", "Ada Birch", "ada.birch@example.com", IsActive: true),
        new("1002", "Ben Maple", "ben.maple@example.com", IsActive: true),
        new("1003", "Cara Aspen-Reed", "cara.aspen-reed@example.com", IsActive: true),
        new("1004", "Dev Cedar", "dev.cedar@example.com", IsActive: false),
        new("1005", "Eli Rowan-Hale", "eli.rowan-hale@example.com", IsActive: true),
    ];

    private static readonly List<Account> Target =
    [
        new("1001", "Ada Birch", "ada.birch@example.com", IsEnabled: true),
        new("1003", "Cara Aspen", "cara.aspen@example.com", IsEnabled: true),
        new("1004", "Dev Cedar", "dev.cedar@example.com", IsEnabled: true),
        new("1005", "Eli Rowan", "eli.rowan@example.com", IsEnabled: false),
        new("1007", "Gus Alder", "gus.alder@example.com", IsEnabled: true),
        new(null, "Front desk kiosk", "kiosk@example.com", IsEnabled: true),
    ];

    private static List<Account> ApplyPlan()
        => SyncApplier.Apply(SyncPlanner.Plan(Source, Target), Source, Target);

    [Fact]
    public void After_the_plan_is_applied_there_is_nothing_left_to_do()
    {
        var after = ApplyPlan();

        Assert.Empty(SyncPlanner.Plan(Source, after));
    }

    [Fact]
    public void Each_kind_of_change_is_carried_out()
    {
        var after = ApplyPlan();

        Assert.Contains(new Account("1002", "Ben Maple", "ben.maple@example.com", IsEnabled: true), after);
        Assert.Contains(new Account("1003", "Cara Aspen-Reed", "cara.aspen-reed@example.com", IsEnabled: true), after);
        Assert.Contains(new Account("1004", "Dev Cedar", "dev.cedar@example.com", IsEnabled: false), after);
        Assert.Contains(new Account("1005", "Eli Rowan-Hale", "eli.rowan-hale@example.com", IsEnabled: true), after);
    }

    [Fact]
    public void Accounts_the_plan_does_not_mention_are_kept_as_they_are()
    {
        var after = ApplyPlan();

        Assert.Contains(new Account("1001", "Ada Birch", "ada.birch@example.com", IsEnabled: true), after);
        Assert.Contains(new Account("1007", "Gus Alder", "gus.alder@example.com", IsEnabled: true), after);
        Assert.Contains(new Account(null, "Front desk kiosk", "kiosk@example.com", IsEnabled: true), after);
        Assert.Equal(Target.Count + 1, after.Count);
    }

    [Fact]
    public void The_lists_passed_in_are_not_changed()
    {
        var before = Target.ToList();

        ApplyPlan();

        Assert.Equal(before, Target);
    }
}