using Prothia.API.Patients.Application.CommandServices;
using Prothia.API.Patients.Domain.Model;
using Prothia.API.Patients.Domain.Model.Aggregates;
using Prothia.API.Patients.Domain.Model.Commands;
using Prothia.API.Patients.Domain.Model.Errors;
using Prothia.API.Patients.Domain.Repositories;
using Prothia.API.Shared.Application.Model;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Patients.Application.Internal.CommandServices;

/// <summary>
/// Defines a service that handles patient-related commands, implementing the <see cref="IPatientCommandService"/> interface to provide methods for creating and managing patient entities within the system.
/// </summary>
/// <param name="patientRepository"></param>
/// <param name="unitOfWork"></param>
public class PatientCommandService(
    IPatientRepository patientRepository,
    IUnitOfWork unitOfWork)
    : IPatientCommandService
{
    public async Task<Result<Patient>> Handle(CreatePatientCommand command,
        CancellationToken cancellationToken = default)
    {
        if (await patientRepository.ExistsByDniAsync(command.Dni, cancellationToken))
            return Result<Patient>.Failure(PatientsErrors.DniAlreadyRegistered, PatientsError.DniAlreadyRegistered);

        var patient = new Patient(command);
        await patientRepository.AddAsync(patient, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Patient>.Success(patient);
    }
}

        
        
