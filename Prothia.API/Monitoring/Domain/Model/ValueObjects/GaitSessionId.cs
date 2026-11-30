using Prothia.API.Shared.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents a unique identifier for a gait session, encapsulating the underlying integer value.
/// </summary>
/// <param name="Value"></param>
public readonly record struct GaitSessionId(int Value) : IEntityId<int>
{
    public static implicit operator int(GaitSessionId id) => id.Value;
    public static implicit operator GaitSessionId(int value) => new(value);

    public override string ToString() => Value.ToString();
}