using System.ComponentModel.DataAnnotations;

namespace Prothia.API.Workshop.Interfaces.Rest.Resources;

/// <summary>
/// Represents the REST request payload for creating a new mechanical alert.
/// </summary>
/// <param name="ProsthesisId">The unique identifier of the prosthesis generating the alert.</param>
/// <param name="SerialNumber">The serial number of the affected prosthesis.</param>
/// <param name="Cycles">The current accumulated usage cycles at the time of the alert.</param>
/// <param name="CycleLimit">The maximum cycle threshold configured for the prosthesis.</param>
/// <param name="PatientName">The optional full name of the patient associated with the prosthesis.</param>
/// <param name="KLevel">The Medicare functional classification level (K-level) of the patient.</param>
/// <param name="Component">The specific mechanical component affected by the alert.</param>
/// <param name="Description">A detailed description of the mechanical issue or anomaly.</param>
/// <param name="Severity">The severity level of the mechanical alert.</param>
/// <param name="OccurredAt">The optional timestamp indicating when the alert occurred.</param>

public record CreateMechanicalAlertResource(
    [Range(1, int.MaxValue, ErrorMessage = "InvalidProsthesisId")]
    int ProsthesisId,
    [Required(ErrorMessage = "RequiredSerialNumber")]
    string SerialNumber,
    [Range(0, int.MaxValue, ErrorMessage = "InvalidAccumulatedCycles")]
    int Cycles,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidCycleLimit")]
    int CycleLimit,
    string? PatientName,
    [Required(ErrorMessage = "RequiredKLevel")]
    string KLevel,
    [Required(ErrorMessage = "RequiredMechanicalComponent")]
    string Component,
    [Required(ErrorMessage = "RequiredMechanicalDescription")]
    string Description,
    [Required(ErrorMessage = "RequiredSeverity")]
    string Severity,
    string? OccurredAt = null);
