namespace Prothia.API.Iam.Domain.Model.Commands;

public record CreateManagedUserCommand(
    string Username,
    string Password,
    string FullName,
    string Email,
    string Role,
    int? PatientId = null,
    int? CreatedByUserId = null);
