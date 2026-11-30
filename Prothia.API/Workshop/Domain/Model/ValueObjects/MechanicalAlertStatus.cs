namespace Prothia.API.Workshop.Domain.Model.ValueObjects;

/// <summary>
/// Specifies the lifecycle statuses for a mechanical alert.
/// </summary>

public enum MechanicalAlertStatus
{
    Pending,
    Scheduled,
    Resolved
}