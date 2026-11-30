using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Queries;

namespace Prothia.API.Workshop.Application.QueryServices;

/// <summary>
/// Interface for handling mechanical alert queries, including retrieval of all mechanical alerts and retrieval of a specific mechanical alert by its ID.
/// </summary>

public interface IMechanicalAlertQueryService
{
    Task<IEnumerable<MechanicalAlerts>> Handle(GetAllMechanicalAlertsQuery query,
        CancellationToken cancellationToken = default);

    Task<MechanicalAlerts?> Handle(GetMechanicalAlertByIdQuery query, CancellationToken cancellationToken = default);
}