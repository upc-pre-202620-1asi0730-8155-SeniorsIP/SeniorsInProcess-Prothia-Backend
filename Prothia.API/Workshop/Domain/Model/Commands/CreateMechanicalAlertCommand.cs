using Prothia.API.Workshop.Domain.Model.ValueObjects;

namespace Prothia.API.Workshop.Domain.Model.Commands;

/// <summary>
/// Represents a command to create a mechanical alert for a prosthesis, including details such as the prosthesis ID, serial number, cycles, cycle limit, patient name, K-level, component, description, severity, occurrence date, and associated clinical professional ID. This command encapsulates the necessary information to initiate the creation of a mechanical alert in the system.
/// </summary>
/// <param name="ProsthesisId"></param>
/// <param name="SerialNumber"></param>
/// <param name="Cycles"></param>
/// <param name="CycleLimit"></param>
/// <param name="PatientName"></param>
/// <param name="KLevel"></param>
/// <param name="Component"></param>
/// <param name="Description"></param>
/// <param name="Severity"></param>
/// <param name="OccurredAt"></param>
/// <param name="ClinicalProfessionalId"></param>

public record CreateMechanicalAlertCommand(
    int ProsthesisId,
    SerialNumber SerialNumber,
    int Cycles,
    int CycleLimit,
    string PatientName,
    WorkshopKLevel KLevel,
    string Component,
    string Description,
    MechanicalAlertSeverity Severity,
    string OccurredAt,
    int? ClinicalProfessionalId = null);