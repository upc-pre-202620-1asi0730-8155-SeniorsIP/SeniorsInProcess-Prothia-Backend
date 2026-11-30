using System.ComponentModel.DataAnnotations;
using Prothia.API.Monitoring.Domain.Model.Aggregates;

namespace Prothia.API.Monitoring.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource model for updating a threshold profile in the monitoring domain. This record encapsulates the necessary data required to update an existing threshold profile, including various biomechanical parameters such as pelvic tilt, asymmetry, cadence, and impact peak. It serves as a data transfer object (DTO) for incoming requests to update threshold profiles via RESTful API endpoints.
/// </summary>
/// <param name="PelvicTilt"></param>
/// <param name="Asymmetry"></param>
/// <param name="Cadence"></param>
/// <param name="ImpactPeak"></param>
public record UpdateThresholdProfileResource(
    [Range(ThresholdProfile.PelvicTiltMin, ThresholdProfile.PelvicTiltMax, ErrorMessage = "InvalidPelvicTilt")]
    int PelvicTilt,
    [Range(ThresholdProfile.AsymmetryMin, ThresholdProfile.AsymmetryMax, ErrorMessage = "InvalidAsymmetry")]
    int Asymmetry,
    [Range(ThresholdProfile.CadenceMin, ThresholdProfile.CadenceMax, ErrorMessage = "InvalidCadence")]
    int Cadence,
    [Range(ThresholdProfile.ImpactPeakMin, ThresholdProfile.ImpactPeakMax, ErrorMessage = "InvalidImpactPeak")]
    double ImpactPeak);
