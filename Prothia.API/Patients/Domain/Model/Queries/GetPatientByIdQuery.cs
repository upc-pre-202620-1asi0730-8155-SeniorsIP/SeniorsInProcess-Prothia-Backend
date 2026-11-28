using Prothia.API.Patients.Domain.Model.ValueObjects;

namespace Prothia.API.Patients.Domain.Model.Queries;

/// <summary>
/// Represents a query to retrieve a patient by their unique identifier (ID).
/// </summary>
/// <param name="Id"></param>
public record GetPatientByIdQuery(PatientId Id) 
{
    public GetPatientByIdQuery(int id) : this(new PatientId(id))
    {
        
    }
};