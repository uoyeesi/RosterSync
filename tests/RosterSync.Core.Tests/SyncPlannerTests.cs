using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace RosterSync.Core.Tests;

public class SyncPlannerTests
{
    private static Person Active(string number, string name = "Ada Example", string email = "ada@example.com")
        => new(number, name, email, IsActive: true);

    private static Person Inactive(string number)
        => new(number, "Ada Example", "ada@example.com", IsActive: false);

    private static Account Enabled(string? number, string name = "Ada Example", string email = "ada@example.com")
        => new(number, name, email, IsEnabled: true);

    private static Account Disabled(string? number)
        => new(number, "Ada Example", "ada@example.com", IsEnabled: false);

    [Fact]
    public void A_new_person_gets_an_account()
    {
        var plan = SyncPlanner.Plan([Active("1001")], []);

        var action = Assert.Single(plan);
        Assert.Equal(SyncActionKind.Create, action.Kind);
        Assert.Equal("1001", action.EmployeeNumber);
    }

    [Fact]
    public void A_person_whose_account_already_matches_needs_nothing()
    {
        Assert.Empty(SyncPlanner.Plan([Active("1001")], [Enabled("1001")]));
    }

    [Fact]
    public void A_changed_name_or_email_is_an_update()
    {
        var plan = SyncPlanner.Plan(
            [Active("1001", name: "Ada Newname"), Active("1002", email: "new@example.com")],
            [Enabled("1001"), Enabled("1002")]);

        Assert.Equal(2, plan.Count);
        Assert.All(plan, action => Assert.Equal(SyncActionKind.Update, action.Kind));
    }

    [Fact]
    public void A_person_marked_inactive_has_their_account_deactivated()
    {
        var action = Assert.Single(SyncPlanner.Plan([Inactive("1001")], [Enabled("1001")]));

        Assert.Equal(SyncActionKind.Deactivate, action.Kind);
    }

    [Fact]
    public void An_inactive_person_with_a_disabled_account_needs_nothing()
    {
        Assert.Empty(SyncPlanner.Plan([Inactive("1001")], [Disabled("1001")]));
    }

    [Fact]
    public void An_inactive_person_with_no_account_is_not_given_one()
    {
        Assert.Empty(SyncPlanner.Plan([Inactive("1001")], []));
    }

    [Fact]
    public void An_active_person_with_a_disabled_account_is_reactivated()
    {
        var action = Assert.Single(SyncPlanner.Plan([Active("1001")], [Disabled("1001")]));

        Assert.Equal(SyncActionKind.Reactivate, action.Kind);
    }

    [Fact]
    public void Accounts_without_an_employee_number_are_never_touched()
    {
        Assert.Empty(SyncPlanner.Plan([], [Enabled(null, name: "Front desk kiosk")]));
    }

    [Fact]
    public void A_person_missing_from_the_source_is_left_alone()
    {
        // Only an explicit "inactive" in the source turns an account off.
        // A missing record may just mean the source sent an incomplete list.
        Assert.Empty(SyncPlanner.Plan([], [Enabled("1001")]));
    }
}