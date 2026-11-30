using Prothia.API.Patients.Domain.Model.ValueObjects;

namespace Prothia.API.Patients.Domain.Model.Commands;

/// <summary>
/// Represents a command to create a new patient in the system, encapsulating all necessary information for patient registration.
/// </summary>
/// <param name="FullName"></param>
/// <param name="Dni"></param>
/// <param name="Age"></param>
/// <param name="EAmputation"></param>
/// <param name="EkLevel"></param>
/// <param name="ProsthesisCode"></param>
/// <param name="ClinicalProfessionalId"></param>
public record CreatePatientCommand(
    FullName FullName,
    Dni Dni,
    int Age,
    EAmputationLevel EAmputation,
    EKLevel EkLevel,
    ProsthesisCode? ProsthesisCode,
    int? ClinicalProfessionalId = null);
