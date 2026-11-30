using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;
using Prothia.API.Shared.Interfaces.Asp.Configuration.Extensions;

namespace Prothia.API.Monitoring.Interfaces.Rest.Transform;

/// <summary>
/// Represents a utility class responsible for transforming CreateAlertResource representations from RESTful API requests into CreateAlertCommand instances suitable for processing within the domain model. This assembler encapsulates the logic required to map the properties of a CreateAlertResource to the corresponding fields in a CreateAlertCommand, ensuring that the data is correctly formatted and structured for domain operations. It serves as a bridge between the presentation layer and the domain layer, facilitating the conversion of API-friendly resources into domain commands for further processing.
/// </summary>
public static class CreateAlertCommandFromResourceAssembler
{
    public static CreateAlertCommand ToCommandFromResource(CreateAlertResource resource) =>
        new(new PatientId(resource.PatientId),
            new DeviationType(resource.DeviationType),
            new ReadingText(resource.RecordedValue),
            new ReadingText(resource.Threshold),
            EnumConversions.Parse<EAlertSeverity>(resource.Severity, nameof(resource.Severity)),
            resource.OccurredAt ?? DateTimeOffset.UtcNow);
}