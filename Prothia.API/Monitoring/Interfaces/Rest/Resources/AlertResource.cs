namespace Prothia.API.Monitoring.Interfaces.Rest.Resources;

/// <summary>
/// Represents a resource model for an alert in the monitoring domain. This record encapsulates the essential information related to an alert, including its unique identifier, associated patient details, deviation type, recorded value, threshold, severity, status, and timestamps for when the alert occurred and was resolved. It serves as a data transfer object (DTO) for conveying alert information between the API and its consumers.
/// </summary>
/// <param name="Id"></param>
/// <param name="PatientId"></param>
/// <param name="PatientName"></param>
/// <param name="DeviationType"></param>
/// <param name="RecordedValue"></param>
/// <param name="Threshold"></param>
/// <param name="Severity"></param>
/// <param name="Status"></param>
/// <param name="OccurredAt"></param>
/// <param name="ResolvedAt"></param>
public record AlertResource(
    int Id,
    int PatientId,
    string PatientName,
    string DeviationType,
    string RecordedValue,
    string Threshold,
    string Severity,
    string Status,
    DateTimeOffset OccurredAt,
    DateTimeOffset? ResolvedAt);