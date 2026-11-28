using System.ComponentModel.DataAnnotations;
using Prothia.API.Patients.Domain.Model.Aggregates;

namespace Prothia.API.Patients.Interfaces.Rest.Resources;

/// <summary>
///  Represents the resource for creating a new patient, containing the necessary information such as full name, DNI, age, amputation type, KLevel, and an optional prosthesis code. This resource is used in RESTful API endpoints to facilitate the creation of patient records in the system.
/// </summary>
/// <param name="FullName"></param>
/// <param name="Dni"></param>
/// <param name="Age"></param>
/// <param name="Amputation"></param>
/// <param name="KLevel"></param>
/// <param name="ProsthesisCode"></param>
public record CreatePatientResource(
    [Required(ErrorMessage = "RequiredFullName")]
    string FullName,
    [Required(ErrorMessage = "RequiredDni")]
    string Dni,
    [Range(Patient.MinAge, Patient.MaxAge, ErrorMessage = "InvalidAge")]
    int Age,
    [Required(ErrorMessage = "RequiredAmputation")]
    string Amputation,
    [Required(ErrorMessage = "RequiredKLevel")]
    string KLevel,
    string? ProsthesisCode = null);