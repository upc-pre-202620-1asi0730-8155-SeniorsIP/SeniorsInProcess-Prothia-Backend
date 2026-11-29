using Prothia.API.Prescriptions.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Model.Events;

namespace Prothia.API.Prescriptions.Domain.Model.Events;

/// <summary>
///     Domain event raised when a new rehabilitation prescription is created for a patient.
/// </summary>
public record PrescriptionCreatedEvent(
    PrescriptionId PrescriptionId,
    PatientId PatientId,
    int PhaseNumber,
    string PhaseName) : IEvent;