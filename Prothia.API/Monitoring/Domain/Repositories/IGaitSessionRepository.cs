using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Monitoring.Domain.Repositories;

/// <summary>
/// Defines the contract for a repository that manages GaitSession entities in the monitoring domain, providing methods to retrieve gait sessions based on specific criteria such as patient ID. This interface extends the IBaseRepository interface, inheriting basic CRUD operations while adding domain-specific query capabilities for gait sessions.
/// </summary>
public interface IGaitSessionRepository : IBaseRepository<GaitSession>
{
    Task<IEnumerable<GaitSession>> FindAllAsync(PatientId? patientId, CancellationToken cancellationToken = default);
}
