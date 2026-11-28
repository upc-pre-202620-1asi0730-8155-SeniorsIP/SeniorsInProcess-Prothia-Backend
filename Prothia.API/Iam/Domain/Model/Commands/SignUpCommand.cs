namespace Prothia.API.Iam.Domain.Model.Commands;

public record SignUpCommand(
    string Username,
    string Password,
    string FullName,
    string Email,
    string? Role = null);
