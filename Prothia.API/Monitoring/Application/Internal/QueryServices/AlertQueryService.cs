using Prothia.API.Monitoring.Application.QueryServices;
using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Queries;
using Prothia.API.Monitoring.Domain.Repositories;

namespace Prothia.API.Monitoring.Application.Internal.QueryServices;

/// <summary>
/// Represents a query service responsible for handling operations related to Alert entities in the monitoring domain. This service provides methods to retrieve alerts based on various criteria, encapsulating the business logic required to manage alert queries. It coordinates with repositories to ensure that alert data is retrieved correctly and efficiently within the application.
/// </summary>
/// <param name="alertRepository"></param>
public class AlertQueryService(IAlertRepository alertRepository) : IAlertQueryService
{
    public async Task<IEnumerable<Alert>> Handle(GetAllAlertsQuery query,
        CancellationToken cancellationToken = default)
    {
        return await alertRepository.FindAllAsync(query.PatientId, query.Status, cancellationToken);
    }

    public async Task<Alert?> Handle(GetAlertByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await alertRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}