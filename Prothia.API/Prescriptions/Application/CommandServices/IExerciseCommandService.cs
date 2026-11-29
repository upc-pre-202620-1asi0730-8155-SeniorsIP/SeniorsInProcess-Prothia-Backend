using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;

namespace Prothia.API.Prescriptions.Application.CommandServices;

/// <summary>
///     Application service contract for handling exercise write commands.
/// </summary>
public interface IExerciseCommandService
{
    /// <summary>Creates a new exercise in the catalog.</summary>
    Task<Result<Exercise>> Handle(CreateExerciseCommand command, CancellationToken cancellationToken = default);
}