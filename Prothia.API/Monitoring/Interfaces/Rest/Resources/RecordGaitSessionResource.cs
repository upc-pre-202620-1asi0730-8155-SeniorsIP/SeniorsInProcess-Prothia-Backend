using System.ComponentModel.DataAnnotations;
namespace Prothia.API.Monitoring.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource model for recording a gait session in the monitoring domain. This record encapsulates the necessary data required to create a new gait session, including patient identification, duration, steps, cadence, symmetry percentage, alerts count, impact peak, and the time of recording. It serves as a data transfer object (DTO) for incoming requests to record gait sessions via RESTful API endpoints.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="DurationMinutes"></param>
/// <param name="Steps"></param>
/// <param name="Cadence"></param>
/// <param name="SymmetryPercent"></param>
/// <param name="AlertsCount"></param>
/// <param name="ImpactPeakNewtons"></param>
/// <param name="RecordedAt"></param>
public record RecordGaitSessionResource(
    [Range(1, int.MaxValue, ErrorMessage = "InvalidPatientId")]
    int PatientId,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidDurationMinutes")]
    int DurationMinutes,
    [Range(0, int.MaxValue, ErrorMessage = "InvalidSteps")]
    int Steps,
    [Range(0, int.MaxValue, ErrorMessage = "InvalidGaitCadence")]
    int Cadence,
    [Range(0, 100, ErrorMessage = "InvalidSymmetryPercent")]
    int SymmetryPercent,
    [Range(0, int.MaxValue, ErrorMessage = "InvalidAlertsCount")]
    int AlertsCount,
    [Range(0, int.MaxValue, ErrorMessage = "InvalidImpactPeakNewtons")]
    int ImpactPeakNewtons,
    DateTimeOffset? RecordedAt = null);