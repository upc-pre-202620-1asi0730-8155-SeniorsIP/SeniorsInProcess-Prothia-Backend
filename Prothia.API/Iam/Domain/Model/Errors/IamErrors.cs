using Prothia.API.Shared.Domain.Model.Errors;

namespace Prothia.API.Iam.Domain.Model.Errors;

public static class IamErrors
{
    public static readonly Error UserNotFound =
        Error.NotFound("Iam.UserNotFound", "The specified user was not found.");

    public static readonly Error UsernameAlreadyTaken =
        Error.Conflict("Iam.UsernameAlreadyTaken", "This username is already taken.");

    public static readonly Error EmailAlreadyTaken =
        Error.Conflict("Iam.EmailAlreadyTaken", "This email address is already registered.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Iam.InvalidCredentials", "Invalid username or password.");

    public static readonly Error InactiveUser =
        Error.Unauthorized("Iam.InactiveUser", "This user account is inactive.");

    public static readonly Error PrivilegeEscalationForbidden =
        Error.Forbidden("Iam.PrivilegeEscalationForbidden", "You are not allowed to register or assign the requested role.");

    public static readonly Error PatientNotFound =
        Error.NotFound("Iam.PatientNotFound", "The specified patient record was not found.");

    public static Error InvalidUserData(string message) =>
        Error.Validation("Iam.InvalidUserData", message);

    public static Error PrivilegeEscalation(string message) =>
        Error.Forbidden("Iam.PrivilegeEscalationForbidden", message);

    public static readonly Error DatabaseError =
        Error.Failure("Iam.DatabaseError", "A database error occurred during the IAM operation.");
}
