using Prothia.API.Patients.Domain.Model.Aggregates;
using Prothia.API.Patients.Domain.Model.Queries;

namespace Prothia.API.Patients.Application.QueryServices;

/// <summary>
///  Defines the contract for a service that handles patient-related queries, providing methods for retrieving patient information based on various criteria such as ID and DNI.
/// </summary>
public interface IPatientQueryService
{
    Task<IEnumerable<Patient>> Handle(GetAllPatientsQuery query, CancellationToken cancellationToken = default);
    Task<Patient?> Handle(GetPatientByIdQuery query, CancellationToken cancellationToken = default);
    Task<Patient?> Handle(GetPatientByDniQuery query, CancellationToken cancellationToken = default);
}
