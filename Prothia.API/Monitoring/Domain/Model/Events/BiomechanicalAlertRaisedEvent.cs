using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Model.Events;

namespace Prothia.API.Monitoring.Domain.Model.Events;

/// <summary>
/// Represents an event that is triggered when a biomechanical alert is raised for a patient, containing information about the alert, patient, and the nature of the alert.
/// </summary>
/// <param name="AlertId"></param>
/// <param name="PatientId"></param>
/// <param name="PatientName"></param>
/// <param name="Type"></param>
/// <param name="Severity"></param>
public record BiomechanicalAlertRaisedEvent(
    AlertId AlertId,
    PatientId PatientId,
    string PatientName,
    string Type,
    string Severity) : IEvent;
