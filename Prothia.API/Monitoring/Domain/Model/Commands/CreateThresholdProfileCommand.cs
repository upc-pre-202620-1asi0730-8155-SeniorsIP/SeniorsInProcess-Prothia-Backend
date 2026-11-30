using Prothia.API.Monitoring.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.Commands;

/// <summary>
/// Represents a command to create a new threshold profile for a patient in the monitoring domain, containing information about the patient and the threshold values for various gait parameters.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="PelvicTilt"></param>
/// <param name="Asymmetry"></param>
/// <param name="Cadence"></param>
/// <param name="ImpactPeak"></param>
public record CreateThresholdProfileCommand(
    PatientId PatientId,
    int PelvicTilt,
    int Asymmetry,
    int Cadence,
    double ImpactPeak);