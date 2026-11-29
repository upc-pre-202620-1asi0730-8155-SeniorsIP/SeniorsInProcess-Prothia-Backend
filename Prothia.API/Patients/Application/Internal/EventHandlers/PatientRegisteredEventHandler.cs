using Prothia.API.Patients.Domain.Model.Events;
using Prothia.API.Shared.Application.Internal.EventHandlers;

namespace Prothia.API.Patients.Application.Internal.EventHandlers;

/// <summary>
///  Handles the <see cref="PatientRegisteredEvent"/> by logging relevant information about the registered patient, including their full name, masked DNI, and EKLevel. This event handler is part of the internal application layer responsible for processing domain events related to patient registration.
/// </summary>
/// <param name="logger"></param>
public class PatientRegisteredEventHandler(ILogger<PatientRegisteredEventHandler> logger)
    : IEventHandler<PatientRegisteredEvent>
{
    public Task Handle(PatientRegisteredEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Processed PatientRegisteredEvent for Patient {FullName} (DNI: {MaskedDni}, EKLevel: {EKLevel})",
            domainEvent.FullName, domainEvent.MaskedDni, domainEvent.EkLevel);
        return Task.CompletedTask;
    }
}