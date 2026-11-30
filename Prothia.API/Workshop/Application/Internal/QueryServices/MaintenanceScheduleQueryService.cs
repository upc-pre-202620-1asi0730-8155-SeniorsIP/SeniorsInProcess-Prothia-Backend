using Prothia.API.Workshop.Application.QueryServices;
using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Queries;
using Prothia.API.Workshop.Domain.Repositories;

namespace Prothia.API.Workshop.Application.Internal.QueryServices;

/// <summary>
/// Represents the query service for handling maintenance schedule queries, including retrieval of all maintenance schedules and retrieval of a specific maintenance schedule by its ID. This service interacts with the maintenance schedule repository to perform necessary operations.
/// </summary>
/// <param name="maintenanceScheduleRepository"></param>

public class MaintenanceScheduleQueryService(IMaintenanceScheduleRepository maintenanceScheduleRepository)
    : IMaintenanceScheduleQueryService
{
    public async Task<IEnumerable<MaintenanceSchedule>> Handle(GetAllMaintenanceSchedulesQuery query,
        CancellationToken cancellationToken = default)
    {
        return await maintenanceScheduleRepository.ListAsNoTrackingAsync(cancellationToken);
    }

    public async Task<MaintenanceSchedule?> Handle(GetMaintenanceScheduleByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        return await maintenanceScheduleRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}