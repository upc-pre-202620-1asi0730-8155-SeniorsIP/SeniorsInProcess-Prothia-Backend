using Prothia.API.Patients.Domain.Model.Aggregates;
using Prothia.API.Patients.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;
using Prothia.API.Shared.Application.Patterns;

namespace Prothia.API.Patients.Application.CommandServices;

/// <summary>
///  Defines the contract for a service that handles patient-related commands, providing methods for creating and managing patient entities within the system.
/// </summary>
public interface IPatientCommandService
{
    Task<Result<Patient>>Handle(CreatePatientCommand command, CancellationToken cancellationToken = default);
}