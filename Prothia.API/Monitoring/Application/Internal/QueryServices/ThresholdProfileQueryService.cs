using Prothia.API.Monitoring.Application.QueryServices;
using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Queries;
using Prothia.API.Monitoring.Domain.Repositories;

namespace Prothia.API.Monitoring.Application.Internal.QueryServices;

/// <summary>
/// Represents a query service responsible for handling operations related to ThresholdProfile entities in the monitoring domain. This service provides methods to retrieve threshold profiles based on various criteria, encapsulating the business logic required to manage threshold profile queries. It coordinates with repositories to ensure that threshold profile data is retrieved correctly and efficiently within the application.
/// </summary>
/// <param name="thresholdProfileRepository"></param>
public class ThresholdProfileQueryService(IThresholdProfileRepository thresholdProfileRepository)
    : IThresholdProfileQueryService
{
    public async Task<IEnumerable<ThresholdProfile>> Handle(GetAllThresholdProfilesQuery query,
        CancellationToken cancellationToken = default)
    {
        return await thresholdProfileRepository.FindAllAsync(query.PatientId, cancellationToken);
    }

    public async Task<ThresholdProfile?> Handle(GetThresholdProfileByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return await thresholdProfileRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}