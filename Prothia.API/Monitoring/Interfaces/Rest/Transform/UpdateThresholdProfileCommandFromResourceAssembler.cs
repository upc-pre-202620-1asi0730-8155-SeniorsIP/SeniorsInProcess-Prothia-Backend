using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;

namespace Prothia.API.Monitoring.Interfaces.Rest.Transform;

/// <summary>
/// Represents a utility class responsible for transforming UpdateThresholdProfileResource representations from RESTful API requests into UpdateThresholdProfileCommand instances suitable for processing within the domain model. This assembler encapsulates the logic required to map the properties of an UpdateThresholdProfileResource to the corresponding fields in an UpdateThresholdProfileCommand, ensuring that the data is correctly formatted and structured for domain operations. It serves as a bridge between the presentation layer and the domain layer, facilitating the conversion of API-friendly resources into domain commands for further processing.
/// </summary>
public class UpdateThresholdProfileCommandFromResourceAssembler
{
    public static UpdateThresholdProfileCommand ToCommandFromResource(int thresholdProfileId,
        UpdateThresholdProfileResource resource) =>
        new(thresholdProfileId, resource.PelvicTilt, resource.Asymmetry, resource.Cadence, resource.ImpactPeak);
}