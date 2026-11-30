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
/// Represents the command service for handling mechanical alert commands, including creation and resolution of mechanical alerts. This service interacts with the mechanical alert repository and prosthesis repository to perform necessary operations and ensures that changes are persisted through the unit of work.
/// </summary>
/// <param name="mechanicalAlertRepository"></param>
/// <param name="prosthesisRepository"></param>
/// <param name="unitOfWork"></param>

public class MechanicalAlertCommandService(
    IMechanicalAlertRepository mechanicalAlertRepository,
    IProsthesisRepository prosthesisRepository,
    IUnitOfWork unitOfWork)
    : IMechanicalAlertCommandService
{
    public async Task<Result<MechanicalAlerts>> Handle(
        CreateMechanicalAlertCommand command, CancellationToken cancellationToken = default)
    {
        var prosthesis = await prosthesisRepository.FindByIdAsync(command.ProsthesisId, cancellationToken);
        if (prosthesis is null)
            return Result<MechanicalAlerts>.Failure(WorkshopErrors.ProsthesisNotFound,
                WorkshopError.ProsthesisNotFound);

        var alert = new MechanicalAlerts(command);
        await mechanicalAlertRepository.AddAsync(alert, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MechanicalAlerts>.Success(alert);
    }

    public async Task<Result<MechanicalAlerts>> Handle(
        SolveMechanicalAlertCommand command, CancellationToken cancellationToken = default)
    {
        var alert = await mechanicalAlertRepository.FindByIdAsync(command.MechanicalAlertId, cancellationToken);
        if (alert is null)
            return Result<MechanicalAlerts>.Failure(WorkshopErrors.MechanicalAlertNotFound,
                WorkshopError.MechanicalAlertNotFound);

        if (alert.IsResolved)
            return Result<MechanicalAlerts>.Failure(WorkshopErrors.MechanicalAlertAlreadyResolved,
                WorkshopError.MechanicalAlertAlreadyResolved);

        alert.Resolve();
        mechanicalAlertRepository.Update(alert);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<MechanicalAlerts>.Success(alert);
    }
}
