using Prothia.API.Workshop.Application.QueryServices;
using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Queries;
using Prothia.API.Workshop.Domain.Repositories;

namespace Prothia.API.Workshop.Application.Internal.QueryServices;

/// <summary>
/// Represents the query service for handling mechanical alert queries, including retrieval of all mechanical alerts and retrieval of a specific mechanical alert by its ID. This service interacts with the mechanical alert repository to perform necessary operations.
/// </summary>
/// <param name="mechanicalAlertRepository"></param>

public class MechanicalAlertQueryService(IMechanicalAlertRepository mechanicalAlertRepository)
    : IMechanicalAlertQueryService
{
    public async Task<IEnumerable<MechanicalAlerts>> Handle(GetAllMechanicalAlertsQuery query,
        CancellationToken cancellationToken = default)
    {
        return await mechanicalAlertRepository.FindAllAsync(query.ProsthesisId, query.Status, cancellationToken);
    }

    public async Task<MechanicalAlerts?> Handle(GetMechanicalAlertByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return await mechanicalAlertRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}