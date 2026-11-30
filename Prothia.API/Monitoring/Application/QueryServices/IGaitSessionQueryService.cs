using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Queries;

namespace Prothia.API.Monitoring.Application.QueryServices;

/// <summary>
/// Represents a query service responsible for handling operations related to GaitSession entities in the monitoring domain. This service provides methods to retrieve gait sessions based on various criteria, encapsulating the business logic required to manage gait session queries. It coordinates with repositories to ensure that gait session data is retrieved correctly and efficiently within the application.
/// </summary>
public interface IGaitSessionQueryService
{
    Task<IEnumerable<GaitSession>> Handle(GetAllGaitSessionsQuery query, CancellationToken cancellationToken = default);
    Task<GaitSession?> Handle(GetGaitSessionByIdQuery query, CancellationToken cancellationToken = default);
}