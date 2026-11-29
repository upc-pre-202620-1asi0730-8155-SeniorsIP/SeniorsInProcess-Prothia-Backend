namespace Prothia.API.Communication.Domain.Model.Queries;

/// <summary>
///     Query to retrieve all clinical messages.
/// </summary>
public record GetAllClinicalMessagesQuery(int? PatientId = null, int? ClinicalProfessionalId = null);