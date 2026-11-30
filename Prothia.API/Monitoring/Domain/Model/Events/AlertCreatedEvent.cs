using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Model.Events;

namespace Prothia.API.Monitoring.Domain.Model.Events;

/// <summary>
/// Represents an event that is triggered when a new alert is created in the monitoring domain, containing information about the patient, deviation type, and severity of the alert.
/// </summary>
/// <param name="PatientId"></param>
/// <param name="DeviationType"></param>
/// <param name="Severity"></param>
public sealed record AlertCreatedEvent(int PatientId, string DeviationType, EAlertSeverity Severity) : IEvent;