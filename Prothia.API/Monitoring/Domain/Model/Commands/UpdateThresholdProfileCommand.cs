namespace Prothia.API.Monitoring.Domain.Model.Commands;

/// <summary>
/// Represents a command to update an existing threshold profile in the monitoring domain, identified by its unique ThresholdProfileId, with new threshold values for various gait parameters.
/// </summary>
/// <param name="ThresholdProfileId"></param>
/// <param name="PelvicTilt"></param>
/// <param name="Asymmetry"></param>
/// <param name="Cadence"></param>
/// <param name="ImpactPeak"></param>
public record UpdateThresholdProfileCommand(
    int ThresholdProfileId,
    int PelvicTilt,
    int Asymmetry,
    int Cadence,
    double ImpactPeak);