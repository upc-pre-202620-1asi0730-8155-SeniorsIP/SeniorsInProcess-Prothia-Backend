using Prothia.API.Patients.Domain.Model.Aggregates;
using Prothia.API.Patients.Interfaces.Rest.Resources;
using Prothia.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

namespace Prothia.API.Patients.Interfaces.Rest.Transform;

/// <summary>
/// Provides methods to transform a <see cref="Patient"/> entity into a <see cref="PatientResource"/>, facilitating the conversion of domain entities into RESTful API resources for patient representation.
/// </summary>
public static class PatientResourceFromEntityAssembler
{
    public static PatientResource ToResourceFromEntity(Patient entity)
    {
        return new PatientResource(
            entity.Id,
            entity.FullName.Value,
            entity.Dni.Value,
            entity.Age,
            entity.EAmputation.ToCamelCaseString(),
            entity.EkLevel.ToString(),
            entity.ProsthesisCode?.Value,
            entity.Adherence,
            entity.Symmetry,
            entity.Status.ToString().ToLowerInvariant());
    }
}