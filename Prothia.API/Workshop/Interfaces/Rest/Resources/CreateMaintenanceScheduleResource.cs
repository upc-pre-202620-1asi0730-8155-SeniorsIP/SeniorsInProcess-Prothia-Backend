using System.ComponentModel.DataAnnotations;

namespace Prothia.API.Workshop.Interfaces.Rest.Resources;

/// <summary>
/// Represents the REST request payload for creating a new maintenance schedule.
/// </summary>
/// <param name="SerialNumber">The unique serial number of the prosthesis to schedule maintenance for.</param>
/// <param name="PatientName">The full name of the patient associated with the prosthesis.</param>
/// <param name="ScheduledDate">The scheduled date for the maintenance intervention.</param>
/// <param name="InterventionType">The type of maintenance intervention to perform.</param>
/// <param name="TechnicianName">The name of the technician assigned to the maintenance.</param>
/// <param name="Status">The initial status of the maintenance schedule.</param>
/// <param name="Notes">Optional additional notes or observations for the maintenance.</param>

public record CreateMaintenanceScheduleResource(
    [Required(ErrorMessage = "RequiredSerialNumber")]
    string SerialNumber,
    [Required(ErrorMessage = "RequiredFullName")]
    string PatientName,
    [Required(ErrorMessage = "RequiredScheduledDate")]
    string ScheduledDate,
    [Required(ErrorMessage = "RequiredInterventionType")]
    string InterventionType,
    [Required(ErrorMessage = "RequiredTechnicianName")]
    string TechnicianName,
    [Required(ErrorMessage = "RequiredMaintenanceStatus")]
    string Status,
    string? Notes = "");
