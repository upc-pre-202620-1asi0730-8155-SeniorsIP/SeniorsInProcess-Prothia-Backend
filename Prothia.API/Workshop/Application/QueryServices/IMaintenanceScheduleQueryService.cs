using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Queries;

namespace Prothia.API.Workshop.Application.QueryServices;

/// <summary>
/// Interface for handling maintenance schedule queries, including retrieval of all maintenance schedules and retrieval of a specific maintenance schedule by its ID.
/// </summary>

public interface IMaintenanceScheduleQueryService
{
    Task<IEnumerable<MaintenanceSchedule>> Handle(GetAllMaintenanceSchedulesQuery query,
        CancellationToken cancellationToken = default);

    Task<MaintenanceSchedule?> Handle(GetMaintenanceScheduleByIdQuery query,
        CancellationToken cancellationToken = default);
}