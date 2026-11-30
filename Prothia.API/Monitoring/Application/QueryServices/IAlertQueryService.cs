using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Queries;

namespace Prothia.API.Monitoring.Application.QueryServices;

/// <summary>
/// Represents a query service responsible for handling operations related to Alert entities in the monitoring domain. This service provides methods to retrieve alerts based on various criteria, encapsulating the business logic required to manage alert queries. It coordinates with repositories to ensure that alert data is retrieved correctly and efficiently within the application.
/// </summary>
public interface IAlertQueryService
{
    Task<IEnumerable<Alert>> Handle(GetAllAlertsQuery query, CancellationToken cancellationToken = default);
    Task<Alert?> Handle(GetAlertByIdQuery query, CancellationToken cancellationToken = default);
}