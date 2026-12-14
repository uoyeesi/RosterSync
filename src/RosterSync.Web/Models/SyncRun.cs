using RosterSync.Core;

namespace RosterSync.Web.Models;

/// <summary>What started a run.</summary>
public enum RunTrigger { Manual, Scheduled }

/// <summary>One time the plan was applied, and what it changed.</summary>
public record SyncRun(int Number, DateTimeOffset RanAt, RunTrigger Trigger, IReadOnlyList<SyncAction> Changes);