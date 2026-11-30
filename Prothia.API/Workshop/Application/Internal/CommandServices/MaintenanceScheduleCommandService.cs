using Prothia.API.Shared.Application.Model;
using Prothia.API.Shared.Domain.Repositories;
using Prothia.API.Workshop.Application.CommandServices;
using Prothia.API.Workshop.Domain.Model;
using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Commands;
using Prothia.API.Workshop.Domain.Model.Errors;
using Prothia.API.Workshop.Domain.Repositories;

namespace Prothia.API.Workshop.Application.Internal.CommandServices;

/// <summary>
/// Implementation of the IMaintenanceScheduleCommandService interface, providing methods to handle maintenance schedule commands such as creation and completion of maintenance schedules.
/// </summary>
/// <param name="maintenanceScheduleRepository"></param>
/// <param name="unitOfWork"></param>

public class MaintenanceScheduleCommandService(
    IMaintenanceScheduleRepository maintenanceScheduleRepository,
    IUnitOfWork unitOfWork)
    : IMaintenanceScheduleCommandService
{
    public async Task<Result<MaintenanceSchedule>> Handle(
        CreateMaintenanceScheduleCommand command, CancellationToken cancellationToken = default)
    {
        var schedule = new MaintenanceSchedule(command);
        await maintenanceScheduleRepository.AddAsync(schedule, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenanceSchedule>.Success(schedule);
    }

    public async Task<Result<MaintenanceSchedule>> CompleteAsync(
        int id, string? notes, CancellationToken cancellationToken = default)
    {
        var schedule = await maintenanceScheduleRepository.FindByIdAsync(id, cancellationToken);
        if (schedule is null)
            return Result<MaintenanceSchedule>.Failure(WorkshopErrors.MaintenanceScheduleNotFound,
                WorkshopError.MaintenanceScheduleNotFound);

        schedule.Complete(notes);
        maintenanceScheduleRepository.Update(schedule);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MaintenanceSchedule>.Success(schedule);
    }
}
