using Prothia.API.Monitoring.Domain.Model.Events;
using Prothia.API.Shared.Application.Internal.EventHandlers;

namespace Prothia.API.Monitoring.Application.Internal.EventHandlers;

/// <summary>
/// Represents an event handler that processes AlertCreatedEvent instances in the monitoring domain. This handler is responsible for executing the necessary logic when an alert is created, such as logging the event details. It implements the IEventHandler interface, ensuring that it can be integrated into the application's event handling infrastructure.
/// </summary>
/// <param name="logger"></param>
public class AlertCreatedEventHandler(ILogger<AlertCreatedEventHandler> logger)
    : IEventHandler<AlertCreatedEvent>
{
    public Task Handle(AlertCreatedEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Processed AlertCreatedEvent for PatientId {PatientId} (Deviation: {DeviationType}, Severity: {Severity})",
            domainEvent.PatientId, domainEvent.DeviationType, domainEvent.Severity);
        return Task.CompletedTask;
    }
}