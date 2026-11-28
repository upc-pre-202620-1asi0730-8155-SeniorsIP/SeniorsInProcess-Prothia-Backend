using Prothia.API.Patients.Application.QueryServices;
using Prothia.API.Patients.Domain.Model.Queries;
using Prothia.API.Patients.Interfaces.ACL;

namespace Prothia.API.Patients.Application.Acl;

/// <summary>
///  Provides a facade for accessing patient-related data and operations, encapsulating the underlying query service to simplify interactions with patient information.
/// </summary>
/// <param name="patientQueryService"></param>
public class PatientsContextFacade(IPatientQueryService patientQueryService) : IPatientsContextFacade
{
    public async Task<bool> ExistsPatientByIdAsync(int patientId, CancellationToken cancellationToken = default)
    {
        if (patientId <= 0) return false;
        var patient = await patientQueryService.Handle(new GetPatientByIdQuery(patientId), cancellationToken);
        return patient is not null;
    }

    public async Task<string?> FetchPatientFullNameByIdAsync(int patientId,
        CancellationToken cancellationToken = default)
    {
        if (patientId <= 0) return null;
        var patient = await patientQueryService.Handle(new GetPatientByIdQuery(patientId), cancellationToken);
        return patient?.FullName.Value;
    }

    public async Task<int?> FetchClinicalProfessionalIdByPatientIdAsync(int patientId,
        CancellationToken cancellationToken = default)
    {
        if (patientId <= 0) return null;
        var patient = await patientQueryService.Handle(new GetPatientByIdQuery(patientId), cancellationToken);
        return patient?.ClinicalProfessionalId;
    }

    public async Task<IReadOnlySet<int>> FetchPatientIdsByClinicalProfessionalIdAsync(int clinicalProfessionalId,
        CancellationToken cancellationToken = default)
    {
        if (clinicalProfessionalId <= 0) return new HashSet<int>();
        var patients = await patientQueryService.Handle(new GetAllPatientsQuery(), cancellationToken);
        return patients
            .Where(p => p.ClinicalProfessionalId == clinicalProfessionalId)
            .Select(p => p.Id)
            .ToHashSet();
    }
}

