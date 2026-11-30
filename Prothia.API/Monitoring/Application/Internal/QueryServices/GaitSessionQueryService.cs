using Prothia.API.Monitoring.Application.QueryServices;
using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Queries;
using Prothia.API.Monitoring.Domain.Repositories;

namespace Prothia.API.Monitoring.Application.Internal.QueryServices;

/// <summary>
/// Represents a query service responsible for handling operations related to GaitSession entities in the monitoring domain. This service provides methods to retrieve gait sessions based on various criteria, encapsulating the business logic required to manage gait session queries. It coordinates with repositories to ensure that gait session data is retrieved correctly and efficiently within the application.
/// </summary>
/// <param name="gaitSessionRepository"></param>
public class GaitSessionQueryService(IGaitSessionRepository gaitSessionRepository) : IGaitSessionQueryService
{
    public async Task<IEnumerable<GaitSession>> Handle(GetAllGaitSessionsQuery query,
        CancellationToken cancellationToken = default)
    {
        return await gaitSessionRepository.FindAllAsync(query.PatientId, cancellationToken);
    }

    public async Task<GaitSession?> Handle(GetGaitSessionByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await gaitSessionRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}