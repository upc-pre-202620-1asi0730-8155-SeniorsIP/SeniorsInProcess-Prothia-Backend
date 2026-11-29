using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.Queries;

namespace Prothia.API.Prescriptions.Application.QueryServices;

/// <summary>
///     Application service contract for querying exercises.
/// </summary>
public interface IExerciseQueryService
{
    /// <summary>Retrieves all catalog exercises without change tracking.</summary>
    Task<IEnumerable<Exercise>> Handle(GetAllExercisesQuery query, CancellationToken cancellationToken = default);

    /// <summary>Retrieves a single exercise by its identifier, or null if not found.</summary>
    Task<Exercise?> Handle(GetExerciseByIdQuery query, CancellationToken cancellationToken = default);
}