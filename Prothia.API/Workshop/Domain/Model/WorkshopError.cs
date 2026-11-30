namespace Prothia.API.Workshop.Domain.Model;

/// <summary>
/// Specifies the domain and operational error codes for the workshop bounded context.
/// </summary>

public enum WorkshopError
{
    None,
    ProsthesisNotFound,
    DuplicateSerialNumber,
    MechanicalAlertNotFound,
    MechanicalAlertAlreadyResolved,
    MaintenanceScheduleNotFound,
    InvalidWorkshopData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}