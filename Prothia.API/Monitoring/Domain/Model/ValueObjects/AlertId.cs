using Prothia.API.Shared.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents the unique identifier for an alert in the monitoring domain.
/// </summary>
/// <param name="Value"></param>
public readonly record struct AlertId(int Value) : IEntityId<int>
{
    public static implicit operator int(AlertId id) => id.Value;
    public static implicit operator AlertId(int value) => new(value);

    public override string ToString() => Value.ToString();
}