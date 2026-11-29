using Prothia.API.Prescriptions.Application.CommandServices;
using Prothia.API.Prescriptions.Application.Internal.OutboundServices.ACL;
using Prothia.API.Prescriptions.Domain.Model;
using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.Commands;
using Prothia.API.Prescriptions.Domain.Model.Errors;
using Prothia.API.Prescriptions.Domain.Repositories;
using Prothia.API.Shared.Application.Model;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Prescriptions.Application.Internal.CommandServices;

/// <summary>
///     Handles commands that create or update <see cref="Prescription" /> aggregates.
/// </summary>
public class PrescriptionCommandService(
    IPrescriptionRepository prescriptionRepository,
    ExternalPatientService externalPatientService,
    IUnitOfWork unitOfWork)
    : IPrescriptionCommandService
{
    /// <summary>Verifies patient existence via the Patients ACL before creating and persisting a prescription.</summary>
    public async Task<Result<Prescription>> Handle(CreatePrescriptionCommand command,
        CancellationToken cancellationToken = default)
    {
        // Cross-context check: ensure the target patient exists in the Patients bounded context.
        var patientExists =
            await externalPatientService.ExistsPatientByIdAsync(command.PatientId, cancellationToken);
        if (!patientExists)
            return Result<Prescription>.Failure(PrescriptionsErrors.PatientNotFound,
                PrescriptionsError.PatientNotFound);

        var prescription = new Prescription(command);
        await prescriptionRepository.AddAsync(prescription, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Prescription>.Success(prescription);
    }

    /// <summary>Loads the prescription, replaces its rehabilitation plan and exercises, and commits the change.</summary>
    public async Task<Result<Prescription>> Handle(UpdatePrescriptionCommand command,
        CancellationToken cancellationToken = default)
    {
        var prescription = await prescriptionRepository.FindByIdAsync(command.PrescriptionId, cancellationToken);
        if (prescription is null)
            return Result<Prescription>.Failure(PrescriptionsErrors.PrescriptionNotFound,
                PrescriptionsError.PrescriptionNotFound);

        prescription.UpdatePlan(
            command.PhaseNumber,
            command.PhaseName,
            command.DurationWeeks,
            command.FrequencyPerWeek,
            command.Exercises);

        prescriptionRepository.Update(prescription);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Prescription>.Success(prescription);
    }
}
