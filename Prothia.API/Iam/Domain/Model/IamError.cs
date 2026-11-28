namespace Prothia.API.Iam.Domain.Model;

public enum IamError
{
    None = 0,
    UserNotFound,
    UsernameAlreadyTaken,
    EmailAlreadyTaken,
    InvalidCredentials,
    InvalidUserData,
    PrivilegeEscalationForbidden,
    PatientNotFound,
    InactiveUser,
    OperationCancelled,
    DatabaseError,
    InternalServerError,
    ExternalServiceError
}
