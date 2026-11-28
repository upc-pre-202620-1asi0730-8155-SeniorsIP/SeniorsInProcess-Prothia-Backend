using Prothia.API.Shared.Domain.Model.Entities;

namespace Prothia.API.Patients.Domain.Model.Aggregates;

/// <summary>
/// Represents a patient entity in the system, encapsulating all relevant information about the patient, including personal details, health status, and associated clinical professional.
/// </summary>
public partial class Patient : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}