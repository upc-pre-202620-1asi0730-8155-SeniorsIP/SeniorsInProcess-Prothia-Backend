namespace Prothia.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents the status of an alert in the monitoring domain, with possible values of Pending and Resolved.
/// </summary>
public enum EAlertStatus
{
    Pending,
    Resolved
}