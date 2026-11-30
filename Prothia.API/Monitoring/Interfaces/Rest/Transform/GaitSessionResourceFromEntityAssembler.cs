using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;
using Prothia.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

namespace Prothia.API.Monitoring.Interfaces.Rest.Transform;

/// <summary>
/// Represents a utility class responsible for transforming GaitSession entities from the domain model into GaitSessionResource representations suitable for RESTful API responses. This assembler encapsulates the logic required to map the properties of a GaitSession entity to the corresponding fields in a GaitSessionResource, ensuring that the data is correctly formatted and structured for client consumption. It serves as a bridge between the domain layer and the presentation layer, facilitating the conversion of domain objects into API-friendly resources.
/// </summary>
public static class GaitSessionResourceFromEntityAssembler
{
    public static GaitSessionResource ToResourceFromEntity(GaitSession entity) =>
        new(entity.Id.Value,
            entity.PatientId.Value,
            entity.RecordedAt,
            entity.DurationMinutes,
            entity.Steps,
            entity.Cadence,
            entity.SymmetryPercent,
            entity.SymmetryGrade.ToCamelCaseString(),
            entity.AlertsCount,
            entity.ImpactPeakNewtons);
}