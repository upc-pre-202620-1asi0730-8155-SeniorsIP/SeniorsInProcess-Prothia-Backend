namespace Prothia.API.Workshop.Interfaces.Rest.Resources;

/// <summary>
/// Represents the REST response payload for a mechanical alert.
/// </summary>
/// <param name="Id">The unique identifier of the mechanical alert.</param>
/// <param name="ProsthesisId">The unique identifier of the prosthesis associated with the alert.</param>
/// <param name="SerialNumber">The serial number of the affected prosthesis.</param>
/// <param name="Cycles">The accumulated usage cycles recorded when the alert occurred.</param>
/// <param name="CycleLimit">The maximum cycle threshold configured for the prosthesis.</param>
/// <param name="PatientName">The full name of the patient associated with the prosthesis.</param>
/// <param name="KLevel">The Medicare functional classification level (K-level) of the patient.</param>
/// <param name="Component">The specific mechanical component affected by the alert.</param>
/// <param name="Description">A detailed description of the mechanical issue or anomaly.</param>
/// <param name="Severity">The severity level of the mechanical alert.</param>
/// <param name="Status">The current lifecycle status of the mechanical alert.</param>
/// <param name="OccurredAt">The timestamp indicating when the alert occurred.</param>

public record MechanicalAlertResource(
    int Id,
    int ProsthesisId,
    string SerialNumber,
    int Cycles,
    int CycleLimit,
    string PatientName,
    string KLevel,
    string Component,
    string Description,
    string Severity,
    string Status,
    string OccurredAt);