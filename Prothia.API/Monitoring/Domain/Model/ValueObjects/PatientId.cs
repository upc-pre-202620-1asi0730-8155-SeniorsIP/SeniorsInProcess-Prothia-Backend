using Prothia.API.Shared.Domain.Model.ValueObjects;

namespace Prothia.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
/// Represents a unique identifier for a patient, encapsulating the underlying integer value.
/// </summary>
public readonly record struct PatientId : IEntityId<int>
{
    public int Value { get; }

    public PatientId(int value)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(nameof(value), value, "PatientId must be greater than zero.");
        Value = value;
    }
    
    public override string ToString() => Value.ToString();
}