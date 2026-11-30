using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;

namespace Prothia.API.Monitoring.Interfaces.Rest.Transform;

/// <summary>
/// Represents a utility class responsible for transforming ThresholdProfile entities from the domain model into ThresholdProfileResource representations suitable for RESTful API responses. This assembler encapsulates the logic required to map the properties of a ThresholdProfile entity to the corresponding fields in a ThresholdProfileResource, ensuring that the data is correctly formatted and structured for client consumption. It serves as a bridge between the domain layer and the presentation layer, facilitating the conversion of domain objects into API-friendly resources.
/// </summary>
public static class ThresholdProfileResourceFromEntityAssembler
{
    public static ThresholdProfileResource ToResourceFromEntity(ThresholdProfile entity) =>
        new(entity.Id.Value, entity.PatientId.Value, entity.PelvicTilt, entity.Asymmetry, entity.Cadence,
            entity.ImpactPeak);
}