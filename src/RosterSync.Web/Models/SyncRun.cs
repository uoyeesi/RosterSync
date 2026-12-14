using RosterSync.Core;

namespace RosterSync.Web.Models;

/// <summary>One time the plan was applied, and what it changed.</summary>
public record SyncRun(int Number, DateTimeOffset RanAt, IReadOnlyList<SyncAction> Changes);