using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Workshop.Domain.Model.Aggregates;

/// <summary>
/// Represents a prosthesis in the workshop domain, including details such as serial number, type, patient name, clinic name, accumulated cycles, cycle limit, last service date, status, battery level, sensor status, K-level, socket type, knee type, foot type, and associated clinical professional ID. This class is an aggregate root in the domain model and encapsulates the business logic related to prostheses.
/// </summary>

public partial class Prosthesis : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}