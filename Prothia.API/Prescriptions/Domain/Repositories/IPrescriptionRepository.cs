using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Prescriptions.Domain.Repositories;

/// <summary>
///     Repository contract for persisting and querying <see cref="Prescription" /> aggregates.
/// </summary>
public interface IPrescriptionRepository : IBaseRepository<Prescription>
{
    /// <summary>Finds a prescription (with its exercises) by strongly-typed ID without change tracking.</summary>
    Task<Prescription?> FindByIdAsNoTrackingAsync(PrescriptionId id, CancellationToken cancellationToken = default);

    /// <summary>Lists all prescriptions belonging to a specific patient without change tracking.</summary>
    Task<IEnumerable<Prescription>> ListByPatientIdAsync(PatientId patientId,
        CancellationToken cancellationToken = default);
}