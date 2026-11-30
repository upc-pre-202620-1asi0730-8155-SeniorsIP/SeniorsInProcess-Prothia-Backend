using System.ComponentModel.DataAnnotations;
using Prothia.API.Monitoring.Domain.Model.Aggregates;

namespace Prothia.API.Monitoring.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource model for creating a threshold profile in the monitoring domain. This record encapsulates the necessary data required to create a new threshold profile, including patient identification and various biomechanical parameters such as pelvic tilt, asymmetry, cadence, and impact peak. It serves as a data transfer object (DTO) for incoming requests to create threshold profiles via RESTful API endpoints.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="PelvicTilt"></param>
/// <param name="Asymmetry"></param>
/// <param name="Cadence"></param>
/// <param name="ImpactPeak"></param>
public record CreateThresholdProfileResource(
    [Range(1, int.MaxValue, ErrorMessage = "InvalidPatientId")]
    int PatientId,
    [Range(ThresholdProfile.PelvicTiltMin, ThresholdProfile.PelvicTiltMax, ErrorMessage = "InvalidPelvicTilt")]
    int PelvicTilt,
    [Range(ThresholdProfile.AsymmetryMin, ThresholdProfile.AsymmetryMax, ErrorMessage = "InvalidAsymmetry")]
    int Asymmetry,
    [Range(ThresholdProfile.CadenceMin, ThresholdProfile.CadenceMax, ErrorMessage = "InvalidCadence")]
    int Cadence,
    [Range(ThresholdProfile.ImpactPeakMin, ThresholdProfile.ImpactPeakMax, ErrorMessage = "InvalidImpactPeak")]
    double ImpactPeak);