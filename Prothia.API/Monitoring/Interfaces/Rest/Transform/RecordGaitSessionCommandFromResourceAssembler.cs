using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Interfaces.Rest.Resources;

namespace Prothia.API.Monitoring.Interfaces.Rest.Transform;

/// <summary>
/// Represents a utility class responsible for transforming RecordGaitSessionResource representations from RESTful API requests into RecordGaitSessionCommand instances suitable for processing within the domain model. This assembler encapsulates the logic required to map the properties of a RecordGaitSessionResource to the corresponding fields in a RecordGaitSessionCommand, ensuring that the data is correctly formatted and structured for domain operations. It serves as a bridge between the presentation layer and the domain layer, facilitating the conversion of API-friendly resources into domain commands for further processing.
/// </summary>
public static class RecordGaitSessionCommandFromResourceAssembler
{
    public static RecordGaitSessionCommand ToCommandFromResource(RecordGaitSessionResource resource) =>
        new(new PatientId(resource.PatientId),
            resource.RecordedAt ?? DateTimeOffset.UtcNow,
            resource.DurationMinutes,
            resource.Steps,
            resource.Cadence,
            resource.SymmetryPercent,
            resource.AlertsCount,
            resource.ImpactPeakNewtons);
}