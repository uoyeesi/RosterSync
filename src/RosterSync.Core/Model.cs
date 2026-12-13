using System;
using System.Collections.Generic;
using System.Text;

namespace RosterSync.Core;

/// <summary>One person as the source system describes them.</summary>
public record Person(string EmployeeNumber, string FullName, string Email, bool IsActive);

/// <summary>One account in the target system. EmployeeNumber is null for accounts that do not belong to an employee.</summary>
public record Account(string? EmployeeNumber, string DisplayName, string Email, bool IsEnabled);

public enum SyncActionKind { Create, Update, Deactivate, Reactivate }

/// <summary>One change the sync wants to make to the target system.</summary>
public record SyncAction(SyncActionKind Kind, string EmployeeNumber, string Reason);