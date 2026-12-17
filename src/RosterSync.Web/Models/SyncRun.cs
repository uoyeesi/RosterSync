using RosterSync.Core;

namespace RosterSync.Web.Models;

/// <summary>What started a run.</summary>
public enum RunTrigger { Manual, Scheduled }

/// <summary>One time the plan was applied, what it changed, and who pressed Apply (none for the schedule).</summary>
public record SyncRun(int Number, DateTimeOffset RanAt, RunTrigger Trigger, IReadOnlyList<SyncAction> Changes, string? StartedBy = null);