using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;

namespace Prothia.API.Monitoring.Interfaces.Rest.Transform;

/// <summary>
/// Represents a utility class responsible for transforming Alert entities from the domain model into AlertResource representations suitable for RESTful API responses. This assembler encapsulates the logic required to map the properties of an Alert entity to the corresponding fields in an AlertResource, ensuring that the data is correctly formatted and structured for client consumption. It serves as a bridge between the domain layer and the presentation layer, facilitating the conversion of domain objects into API-friendly resources.
/// </summary>
public class AlertResourceFromEntityAssembler
{
    public static AlertResource ToResourceFromEntity(Alert entity) =>
        new(entity.Id.Value,
            entity.PatientId.Value,
            entity.PatientName,
            entity.DeviationType.Value,
            entity.RecordedValue.Value,
            entity.Threshold.Value,
            entity.Severity.ToString().ToLowerInvariant(),
            entity.Status.ToString().ToLowerInvariant(),
            entity.OccurredAt,
            entity.ResolvedAt);
}