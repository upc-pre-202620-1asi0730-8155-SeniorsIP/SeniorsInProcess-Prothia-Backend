using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;

namespace Prothia.API.Monitoring.Application.CommandServices;

/// <summary>
/// Defines the contract for a command service that handles operations related to Alert entities in the monitoring domain. This interface provides methods to create and solve alerts, encapsulating the business logic required to manage alert lifecycles. Implementations of this interface are responsible for coordinating with repositories and other services to ensure that alerts are processed correctly and consistently within the application.
/// </summary>
public interface IAlertCommandService
{
    Task<Result<Alert>> Handle(CreateAlertCommand command, CancellationToken cancellationToken = default);
    Task<Result<Alert>> Handle(SolveAlertCommand command, CancellationToken cancellationToken = default);
}
