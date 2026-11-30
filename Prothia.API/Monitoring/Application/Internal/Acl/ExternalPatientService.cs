using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Patients.Interfaces.ACL;

namespace Prothia.API.Monitoring.Application.Internal.Acl;

/// <summary>
/// Represents a service that provides access to patient-related information from an external patients context, facilitating the retrieval of patient existence, full names, clinical professional IDs, and associated patient IDs. This service acts as an abstraction layer over the IPatientsContextFacade, enabling the monitoring application to interact with patient data without directly coupling to the underlying implementation of the patients context.
/// </summary>
/// <param name="patientsContextFacade"></param>
public class ExternalPatientService(IPatientsContextFacade patientsContextFacade)
{
    public Task<bool> ExistsPatientByIdAsync(PatientId patientId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.ExistsPatientByIdAsync(patientId.Value, cancellationToken);

    public Task<string?> FetchPatientFullNameByIdAsync(PatientId patientId,
        CancellationToken cancellationToken = default) =>
        patientsContextFacade.FetchPatientFullNameByIdAsync(patientId.Value, cancellationToken);

    public Task<int?> FetchClinicalProfessionalIdByPatientIdAsync(int patientId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.FetchClinicalProfessionalIdByPatientIdAsync(patientId, cancellationToken);

    public Task<IReadOnlySet<int>> FetchPatientIdsByClinicalProfessionalIdAsync(int clinicalProfessionalId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.FetchPatientIdsByClinicalProfessionalIdAsync(clinicalProfessionalId, cancellationToken);
}
