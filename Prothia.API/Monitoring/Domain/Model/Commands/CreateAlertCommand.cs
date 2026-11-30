using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Commands;

/// <summary>
/// Represents a command to create a new alert in the monitoring domain, containing information about the patient, deviation type, recorded value, threshold, severity, and the time the alert occurred.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="DeviationType"></param>
/// <param name="RecordedValue"></param>
/// <param name="Threshold"></param>
/// <param name="Severity"></param>
/// <param name="OccurredAt"></param>
public record CreateAlertCommand(
    PatientId PatientId,
    DeviationType  DeviationType,
    ReadingText RecordedValue,
    ReadingText Threshold,
    EAlertSeverity Severity,
    DateTimeOffset OccurredAt);