using Prothia.API.Patients.Domain.Model.ValueObjects;

namespace Prothia.API.Patients.Domain.Model.Queries;

/// <summary>
///  Represents a query to retrieve a patient by their unique DNI (Documento Nacional de Identidad).
/// </summary>
/// <param name="Dni"></param>
public record GetPatientByDniQuery(Dni Dni);