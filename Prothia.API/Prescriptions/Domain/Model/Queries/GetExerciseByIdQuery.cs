using Prothia.API.Prescriptions.Domain.Model.ValueObjects;

namespace Prothia.API.Prescriptions.Domain.Model.Queries;

/// <summary>
///     Query to retrieve a single exercise by its strongly-typed identifier.
/// </summary>
public record GetExerciseByIdQuery(ExerciseId Id)
{
    /// <summary>Convenience constructor that wraps a primitive integer ID into an <see cref="ExerciseId" />.</summary>
    public GetExerciseByIdQuery(int id) : this(new ExerciseId(id))
    {
    }
}