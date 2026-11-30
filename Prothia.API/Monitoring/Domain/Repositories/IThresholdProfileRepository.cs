using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Monitoring.Domain.Repositories;

/// <summary>
/// Defines the contract for a repository that manages ThresholdProfile entities in the monitoring domain, providing methods to retrieve threshold profiles based on specific criteria such as patient ID. This interface extends the IBaseRepository interface, inheriting basic CRUD operations while adding domain-specific query capabilities for threshold profiles.
/// </summary>
public interface IThresholdProfileRepository : IBaseRepository<ThresholdProfile>
{
    Task<IEnumerable<ThresholdProfile>> FindAllAsync(PatientId? patientId,
        CancellationToken cancellationToken = default);
    Task<ThresholdProfile?> FindByPatientIdAsync(PatientId patientId, CancellationToken cancellationToken = default);
}