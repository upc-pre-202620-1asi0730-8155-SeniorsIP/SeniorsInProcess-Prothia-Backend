using Prothia.API.Patients.Application.QueryServices;
using Prothia.API.Patients.Domain.Model.Aggregates;
using Prothia.API.Patients.Domain.Model.Queries;
using Prothia.API.Patients.Domain.Repositories;

namespace Prothia.API.Patients.Application.Internal.QueryServices;

/// <summary>
///  Provides a service for querying patient-related data, implementing the <see cref="IPatientQueryService"/> interface to facilitate retrieval of patient information based on various criteria such as ID and DNI.
/// </summary>
/// <param name="patientRepository"></param>
public class PatientQueryService(IPatientRepository patientRepository) : IPatientQueryService
{
    public async Task<IEnumerable<Patient>> Handle(GetAllPatientsQuery query,
        CancellationToken cancellationToken = default)
    {
        return await patientRepository.ListAsync(cancellationToken);
    }
    
    public async Task<Patient?> Handle(GetPatientByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await patientRepository.FindByIdAsync(query.Id, cancellationToken);
    }
    
    public async Task<Patient?> Handle(GetPatientByDniQuery query, CancellationToken cancellationToken = default)
    {
        return await patientRepository.FindByDniAsync(query.Dni, cancellationToken);
    }
}