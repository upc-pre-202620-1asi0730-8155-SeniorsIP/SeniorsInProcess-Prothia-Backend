using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.Queries;

namespace Prothia.API.Prescriptions.Application.QueryServices;

/// <summary>
///     Application service contract for querying rehabilitation prescriptions.
/// </summary>
public interface IPrescriptionQueryService
{
    /// <summary>Retrieves prescriptions, optionally filtered by patient ID.</summary>
    Task<IEnumerable<Prescription>> Handle(GetAllPrescriptionsQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves a single prescription by its identifier, or null if not found.</summary>
    Task<Prescription?> Handle(GetPrescriptionByIdQuery query, CancellationToken cancellationToken = default);
}