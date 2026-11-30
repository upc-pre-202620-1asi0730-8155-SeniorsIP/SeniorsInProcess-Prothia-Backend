using System.ComponentModel.DataAnnotations;

namespace Prothia.API.Communication.Interfaces.Rest.Resources;

/// <summary>
///     Represents the data required to create a clinical message.
///     Sender identity fields are optional on the wire and unconditionally derived from JWT claims on the server.
/// </summary>
public record CreateClinicalMessageResource(
    [Required(ErrorMessage = "RequiredMessageText")]
    string Text,
    string? Sender = null,
    string? SenderName = null,
    string? SenderRole = null,
    string? Timestamp = null,
    bool IsSystem = false,
    string? Status = null,
    int? PatientId = null);