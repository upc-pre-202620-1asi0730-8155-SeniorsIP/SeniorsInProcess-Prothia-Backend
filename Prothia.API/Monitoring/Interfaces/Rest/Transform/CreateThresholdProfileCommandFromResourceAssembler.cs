using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;

namespace Prothia.API.Monitoring.Interfaces.Rest.Transform;

/// <summary>
/// Represents a utility class responsible for transforming CreateThresholdProfileResource representations from RESTful API requests into CreateThresholdProfileCommand instances suitable for processing within the domain model. This assembler encapsulates the logic required to map the properties of a CreateThresholdProfileResource to the corresponding fields in a CreateThresholdProfileCommand, ensuring that the data is correctly formatted and structured for domain operations. It serves as a bridge between the presentation layer and the domain layer, facilitating the conversion of API-friendly resources into domain commands for further processing.
/// </summary>
public static class CreateThresholdProfileCommandFromResourceAssembler
{
    public static CreateThresholdProfileCommand ToCommandFromResource(CreateThresholdProfileResource resource) =>
        new(new PatientId(resource.PatientId), resource.PelvicTilt, resource.Asymmetry, resource.Cadence,
            resource.ImpactPeak);
}