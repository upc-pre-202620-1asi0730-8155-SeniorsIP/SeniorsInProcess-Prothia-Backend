using System.ComponentModel.DataAnnotations;

namespace Prothia.API.Monitoring.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource model for creating an alert in the monitoring domain. This record encapsulates the necessary data required to create a new alert, including patient identification, deviation type, recorded value, threshold, severity, and the time of occurrence. It serves as a data transfer object (DTO) for incoming requests to create alerts via RESTful API endpoints.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="DeviationType"></param>
/// <param name="RecordedValue"></param>
/// <param name="Threshold"></param>
/// <param name="Severity"></param>
/// <param name="OccurredAt"></param>
public record CreateAlertResource(
    [Range(1, int.MaxValue, ErrorMessage = "InvalidPatientId")]
    int PatientId,
    [Required(ErrorMessage = "RequiredDeviationType")]
    string DeviationType,
    [Required(ErrorMessage = "RequiredRecordedValue")]
    string RecordedValue,
    [Required(ErrorMessage = "RequiredAlertThreshold")]
    string Threshold,
    [Required(ErrorMessage = "RequiredSeverity")]
    string Severity,
    DateTimeOffset? OccurredAt = null);