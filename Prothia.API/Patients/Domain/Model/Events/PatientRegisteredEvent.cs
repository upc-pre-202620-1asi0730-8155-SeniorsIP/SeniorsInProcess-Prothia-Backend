using Prothia.API.Patients.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Model.Events;

namespace Prothia.API.Patients.Domain.Model.Events;

/// <summary>
/// Represents the event that is triggered when a new patient is registered in the system.
/// </summary>
/// <param name="FullName"></param>
/// <param name="MaskedDni"></param>
/// <param name="EkLevel"></param>
public sealed record PatientRegisteredEvent(string FullName, string MaskedDni, EKLevel EkLevel) : IEvent;
