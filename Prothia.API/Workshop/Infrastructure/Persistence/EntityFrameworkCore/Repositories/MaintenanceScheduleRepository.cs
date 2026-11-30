using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Repositories;

namespace Prothia.API.Workshop.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Entity Framework Core repository implementation for managing <see cref="MaintenanceSchedule"/> aggregates.
/// </summary>
/// <param name="context">The application database context used for persistence operations.</param>

public class MaintenanceScheduleRepository(AppDbContext context)
    : BaseRepository<MaintenanceSchedule>(context), IMaintenanceScheduleRepository
{
}