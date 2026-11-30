using Prothia.API.Workshop.Domain.Model.ValueObjects;

namespace Prothia.API.Workshop.Domain.Model.Commands;

/// <summary>
/// Represents a command to create a maintenance schedule for a prosthesis, including details such as the serial number, patient name, scheduled date, intervention type, technician name, status, notes, and associated clinical professional ID. This command is used to encapsulate the necessary information for creating a new maintenance schedule in the system.
/// </summary>
/// <param name="SerialNumber"></param>
/// <param name="PatientName"></param>
/// <param name="ScheduledDate"></param>
/// <param name="InterventionType"></param>
/// <param name="TechnicianName"></param>
/// <param name="Status"></param>
/// <param name="Notes"></param>
/// <param name="ClinicalProfessionalId"></param>

public record CreateMaintenanceScheduleCommand(
    SerialNumber SerialNumber,
    string PatientName,
    string ScheduledDate,
    string InterventionType,
    string TechnicianName,
    MaintenanceStatus Status,
    string Notes,
    int? ClinicalProfessionalId = null);