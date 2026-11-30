namespace Prothia.API.Workshop.Interfaces.Rest.Resources;

/// <summary>
/// Represents the REST response payload for a maintenance schedule.
/// </summary>
/// <param name="Id">The unique identifier of the maintenance schedule.</param>
/// <param name="SerialNumber">The serial number of the prosthesis scheduled for maintenance.</param>
/// <param name="PatientName">The full name of the patient associated with the prosthesis.</param>
/// <param name="ScheduledDate">The scheduled date for the maintenance intervention.</param>
/// <param name="InterventionType">The type of maintenance intervention to perform.</param>
/// <param name="TechnicianName">The name of the technician assigned to the maintenance.</param>
/// <param name="Status">The current status of the maintenance schedule.</param>
/// <param name="Notes">Additional notes or observations regarding the maintenance.</param>

public record MaintenanceScheduleResource(
    int Id,
    string SerialNumber,
    string PatientName,
    string ScheduledDate,
    string InterventionType,
    string TechnicianName,
    string Status,
    string Notes);