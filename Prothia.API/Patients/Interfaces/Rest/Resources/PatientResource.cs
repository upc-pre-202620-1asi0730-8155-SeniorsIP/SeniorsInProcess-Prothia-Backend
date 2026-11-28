namespace Prothia.API.Patients.Interfaces.Rest.Resources;

/// <summary>
/// Represents the resource for a patient, containing essential information such as ID, full name, DNI, age, amputation type, KLevel, prosthesis code, adherence, symmetry, and status. This resource is used in RESTful API endpoints to facilitate the retrieval and representation of patient data in the system.
/// </summary>
/// <param name="Id"></param>
/// <param name="FullName"></param>
/// <param name="Dni"></param>
/// <param name="Age"></param>
/// <param name="Amputation"></param>
/// <param name="KLevel"></param>
/// <param name="ProsthesisCode"></param>
/// <param name="Adherence"></param>
/// <param name="Symmetry"></param>
/// <param name="Status"></param>
public record PatientResource(
    int Id,
    string FullName,
    string Dni,
    int Age,
    string Amputation,
    string KLevel,
    string? ProsthesisCode,
    int Adherence,
    int Symmetry,
    string Status);