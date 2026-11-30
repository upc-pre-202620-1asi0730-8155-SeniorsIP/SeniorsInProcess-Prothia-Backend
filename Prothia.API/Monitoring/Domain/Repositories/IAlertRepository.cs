using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Monitoring.Domain.Repositories;

/// <summary>
/// Defines the contract for a repository that manages Alert entities in the monitoring domain, providing methods to retrieve alerts based on specific criteria such as patient ID and alert status. This interface extends the IBaseRepository interface, inheriting basic CRUD operations while adding domain-specific query capabilities for alerts.
/// </summary>
public interface IAlertRepository : IBaseRepository<Alert>
{
    Task<IEnumerable<Alert>> FindAllAsync(PatientId? patientId, EAlertStatus? status,
        CancellationToken cancellationToken = default);
}
