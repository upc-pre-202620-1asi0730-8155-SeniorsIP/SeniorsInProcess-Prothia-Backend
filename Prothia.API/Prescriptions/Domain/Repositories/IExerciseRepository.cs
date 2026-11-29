using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Prescriptions.Domain.Repositories;

/// <summary>
///     Repository contract for persisting and querying <see cref="Exercise" /> aggregates.
/// </summary>
public interface IExerciseRepository : IBaseRepository<Exercise>
{
    /// <summary>Finds an exercise by strongly-typed ID without change tracking.</summary>
    Task<Exercise?> FindByIdAsNoTrackingAsync(ExerciseId id, CancellationToken cancellationToken = default);

    /// <summary>Finds an exercise by its unique name.</summary>
    Task<Exercise?> FindByNameAsync(ExerciseName name, CancellationToken cancellationToken = default);
}