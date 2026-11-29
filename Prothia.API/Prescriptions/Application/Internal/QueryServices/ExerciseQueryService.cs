using Prothia.API.Prescriptions.Application.QueryServices;
using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.Queries;
using Prothia.API.Prescriptions.Domain.Repositories;

namespace Prothia.API.Prescriptions.Application.Internal.QueryServices;

/// <summary>
///     Handles read-only queries against the <see cref="Exercise" /> catalog.
/// </summary>
public class ExerciseQueryService(IExerciseRepository exerciseRepository) : IExerciseQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<Exercise>> Handle(GetAllExercisesQuery query,
        CancellationToken cancellationToken = default)
    {
        return await exerciseRepository.ListAsNoTrackingAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Exercise?> Handle(GetExerciseByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await exerciseRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }
}