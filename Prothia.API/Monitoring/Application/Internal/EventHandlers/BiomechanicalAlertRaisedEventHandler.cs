using Prothia.API.Monitoring.Domain.Model.Events;
using Prothia.API.Shared.Application.Internal.EventHandlers;

namespace Prothia.API.Monitoring.Application.Internal.EventHandlers;

/// <summary>
/// Represents an event handler that processes BiomechanicalAlertRaisedEvent instances in the monitoring domain. This handler is responsible for executing the necessary logic when a biomechanical alert is raised, such as logging the event details. It implements the IEventHandler interface, ensuring that it can be integrated into the application's event handling infrastructure.
/// </summary>
/// <param name="logger"></param>
public class BiomechanicalAlertRaisedEventHandler(ILogger<BiomechanicalAlertRaisedEventHandler> logger)
    : IEventHandler<BiomechanicalAlertRaisedEvent>
{
    public Task Handle(BiomechanicalAlertRaisedEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Biomechanical alert raised for patient {PatientName} (PatientId: {PatientId}, AlertId: {AlertId}, Type: {Type}, Severity: {Severity})",
            domainEvent.PatientName,
            domainEvent.PatientId.Value,
            domainEvent.AlertId.Value,
            domainEvent.Type,
            domainEvent.Severity);
        return Task.CompletedTask;
    }
}