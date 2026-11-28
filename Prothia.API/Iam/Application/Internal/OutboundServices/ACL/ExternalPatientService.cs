using Prothia.API.Patients.Interfaces.ACL;

namespace Prothia.API.Iam.Application.Internal.OutboundServices.ACL;

/// <summary>
///     Anti-corruption layer adapter: translates IAM's patient-existence needs into calls to the Patients context facade.
/// </summary>
public class ExternalPatientService(IPatientsContextFacade patientsContextFacade)
{
    public Task<bool> ExistsPatientByIdAsync(int patientId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.ExistsPatientByIdAsync(patientId, cancellationToken);

    public Task<int?> FetchClinicalProfessionalIdByPatientIdAsync(int patientId, CancellationToken cancellationToken = default) =>
        patientsContextFacade.FetchClinicalProfessionalIdByPatientIdAsync(patientId, cancellationToken);
}
