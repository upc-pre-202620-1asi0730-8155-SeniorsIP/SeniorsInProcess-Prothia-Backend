using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;

namespace Prothia.API.Monitoring.Application.CommandServices;

/// <summary>
/// Defines the contract for a command service that handles operations related to GaitSession entities in the monitoring domain. This interface provides methods to record gait sessions, encapsulating the business logic required to manage gait session lifecycles. Implementations of this interface are responsible for coordinating with repositories and other services to ensure that gait sessions are processed correctly and consistently within the application.
/// </summary>
public interface IGaitSessionCommandService
{
    Task<Result<GaitSession>> Handle(RecordGaitSessionCommand command, CancellationToken cancellationToken = default);
}