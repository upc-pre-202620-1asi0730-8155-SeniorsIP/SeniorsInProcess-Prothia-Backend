using Prothia.API.Prescriptions.Domain.Model.ValueObjects;

namespace Prothia.API.Prescriptions.Domain.Model.Queries;

/// <summary>
///     Query to retrieve a single prescription by its strongly-typed identifier.
/// </summary>
public record GetPrescriptionByIdQuery(PrescriptionId Id)
{
    /// <summary>Convenience constructor that wraps a primitive integer ID into a <see cref="PrescriptionId" />.</summary>
    public GetPrescriptionByIdQuery(int id) : this(new PrescriptionId(id))
    {
    }
}