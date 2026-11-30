using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;

namespace Prothia.API.Monitoring.Application.CommandServices;

/// <summary>
/// Defines the contract for a command service that handles operations related to ThresholdProfile entities in the monitoring domain. This interface provides methods to create and update threshold profiles, encapsulating the business logic required to manage threshold profile lifecycles. Implementations of this interface are responsible for coordinating with repositories and other services to ensure that threshold profiles are processed correctly and consistently within the application.
/// </summary>
public interface IThresholdProfileCommandService
{
    Task<Result<ThresholdProfile>> Handle(CreateThresholdProfileCommand command,
        CancellationToken cancellationToken = default);
    Task<Result<ThresholdProfile>> Handle(UpdateThresholdProfileCommand command,
        CancellationToken cancellationToken = default);
}
