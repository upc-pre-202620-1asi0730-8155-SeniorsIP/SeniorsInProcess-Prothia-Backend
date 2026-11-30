namespace Prothia.API.Monitoring.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource model for a threshold profile in the monitoring domain. This record encapsulates the necessary data required to represent a threshold profile, including its unique identifier, associated patient identification, and various biomechanical parameters such as pelvic tilt, asymmetry, cadence, and impact peak. It serves as a data transfer object (DTO) for outgoing responses from RESTful API endpoints.
/// </summary>
/// <param name="Id"></param>
/// <param name="PatientId"></param>
/// <param name="PelvicTilt"></param>
/// <param name="Asymmetry"></param>
/// <param name="Cadence"></param>
/// <param name="ImpactPeak"></param>
public record ThresholdProfileResource(
    int Id,
    int PatientId,
    int PelvicTilt,
    int Asymmetry,
    int Cadence,
    double ImpactPeak);