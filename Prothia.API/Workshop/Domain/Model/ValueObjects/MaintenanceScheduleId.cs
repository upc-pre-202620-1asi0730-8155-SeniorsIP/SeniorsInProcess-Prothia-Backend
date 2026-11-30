using Prothia.API.Shared.Domain.Model.ValueObjects;

namespace Prothia.API.Workshop.Domain.Model.ValueObjects;

/// <summary>
/// Represents a unique identifier for a maintenance schedule in the workshop domain. This value object encapsulates the integer value of the maintenance schedule ID and provides implicit conversions to and from integers. It also includes an empty instance representing a default or uninitialized state. This struct is used to ensure type safety and clarity when working with maintenance schedule identifiers within the application.
/// </summary>
/// <param name="Value"></param>

public readonly record struct MaintenanceScheduleId(int Value) : IEntityId<int>
{
    public static MaintenanceScheduleId Empty => new(0);
    public static implicit operator int(MaintenanceScheduleId id) => id.Value;
    public static implicit operator MaintenanceScheduleId(int value) => new(value);
    public override string ToString() => Value.ToString();
}