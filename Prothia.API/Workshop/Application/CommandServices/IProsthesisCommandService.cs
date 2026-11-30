using Prothia.API.Shared.Application.Model;
using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Commands;

namespace Prothia.API.Workshop.Application.CommandServices;

/// <summary>
/// Interface for handling prosthesis commands, including creation and association of prostheses with patients and clinics.
/// </summary>

public interface IProsthesisCommandService
{
    Task<Result<Prosthesis>> Handle(CreateProsthesisCommand command,
        CancellationToken cancellationToken = default);

    Task<Result<Prosthesis>> AssociateAsync(int id, string? patientName, string? clinicName,
        CancellationToken cancellationToken = default);
}
