using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Workshop.Domain.Model.Aggregates;

/// <summary>
/// Represents a maintenance schedule for a prosthesis, including details such as the serial number, patient name, scheduled date, intervention type, technician name, status, notes, and associated clinical professional ID. This class is an aggregate root in the domain model and encapsulates the business logic related to maintenance schedules.
/// </summary>

public partial class MaintenanceSchedule : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}