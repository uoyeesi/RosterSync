using RosterSync.Core;
using RosterSync.Web.Models;

namespace RosterSync.Web.Data;

/// <summary>A person in the source system's table.</summary>
public class PersonRow
{
    public int Id { get; set; }
    public required string EmployeeNumber { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>An account in the target system's table.</summary>
public class AccountRow
{
    public int Id { get; set; }
    public string? EmployeeNumber { get; set; }
    public required string DisplayName { get; set; }
    public required string Email { get; set; }
    public bool IsEnabled { get; set; }
}

/// <summary>One time the plan was applied.</summary>
public class RunRow
{
    public int Id { get; set; }
    public DateTime RanAtUtc { get; set; }
    public RunTrigger TriggeredBy { get; set; }

    /// <summary>The name of whoever pressed Apply. Empty for a scheduled run.</summary>
    public string? StartedBy { get; set; }
    public List<RunChangeRow> Changes { get; set; } = [];
}

/// <summary>One change made during a run.</summary>
public class RunChangeRow
{
    public int Id { get; set; }
    public int RunRowId { get; set; }
    public SyncActionKind Kind { get; set; }
    public required string EmployeeNumber { get; set; }
    public required string Reason { get; set; }
}