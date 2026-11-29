using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;

namespace Prothia.API.Prescriptions.Application.CommandServices;

/// <summary>
///     Application service contract for handling rehabilitation prescription write commands.
/// </summary>
public interface IPrescriptionCommandService
{
    /// <summary>Creates a new rehabilitation prescription for a patient.</summary>
    Task<Result<Prescription>> Handle(CreatePrescriptionCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>Updates an existing prescription's rehabilitation plan and exercises.</summary>
    Task<Result<Prescription>> Handle(UpdatePrescriptionCommand command,
        CancellationToken cancellationToken = default);
}