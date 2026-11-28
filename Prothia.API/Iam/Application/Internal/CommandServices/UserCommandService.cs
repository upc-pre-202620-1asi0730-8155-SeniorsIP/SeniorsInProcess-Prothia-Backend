using System.Net.Mail;
using System.Text.RegularExpressions;
using Cortex.Mediator;
using Microsoft.EntityFrameworkCore;
using Prothia.API.Iam.Application.CommandServices;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Application.Internal.OutboundServices.ACL;
using Prothia.API.Iam.Domain.Model;
using Prothia.API.Iam.Domain.Model.Aggregates;
using Prothia.API.Iam.Domain.Model.Commands;
using Prothia.API.Iam.Domain.Model.Errors;
using Prothia.API.Iam.Domain.Model.Events;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Iam.Domain.Repositories;
using Prothia.API.Shared.Application.Extensions;
using Prothia.API.Shared.Application.Model;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Iam.Application.Internal.CommandServices;

public partial class UserCommandService(
    IUserRepository userRepository,
    ITokenService tokenService,
    IHashingService hashingService,
    ExternalPatientService externalPatientService,
    IUnitOfWork unitOfWork,
    IMediator mediator) : IUserCommandService
{
    private const int MinUsernameLength = 3;
    private const int MaxUsernameLength = 64;
    private const int MinPasswordLength = 8;
    private const int MaxPasswordLength = 128;
    private const int MinFullNameLength = 2;
    private const int MaxFullNameLength = 120;
    private const int MaxEmailLength = 160;

    [GeneratedRegex("^[a-zA-Z0-9._-]+$", RegexOptions.Compiled)]
    private static partial Regex UsernameRegex();

    public async Task<Result<(User user, string token)>> Handle(
        SignInCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Username) || string.IsNullOrWhiteSpace(command.Password))
        {
            return Result<(User user, string token)>.Failure(
                IamErrors.InvalidUserData("Username and password are required."),
                IamError.InvalidUserData);
        }

        var user = await userRepository.FindByUsernameAsync(command.Username, cancellationToken);

        if (user is null || !hashingService.VerifyPassword(command.Password, user.PasswordHash))
        {
            return Result<(User user, string token)>.Failure(
                IamErrors.InvalidCredentials,
                IamError.InvalidCredentials);
        }

        if (!user.IsActive)
        {
            return Result<(User user, string token)>.Failure(
                IamErrors.InactiveUser,
                IamError.InactiveUser);
        }

        var token = tokenService.GenerateToken(user);
        return Result<(User user, string token)>.Success((user, token));
    }

    public async Task<Result<User>> Handle(
        SignUpCommand command,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(command.Role))
        {
            var requestedRole = command.Role.Trim();
            if (!string.Equals(requestedRole, nameof(ERole.ClinicalProfessional), StringComparison.OrdinalIgnoreCase))
            {
                return Result<User>.Failure(
                    IamErrors.PrivilegeEscalation("Public registration only allows ClinicalProfessional accounts."),
                    IamError.PrivilegeEscalationForbidden);
            }
        }

        return await CreateUserInternalAsync(
            command.Username,
            command.Password,
            command.FullName,
            command.Email,
            ERole.ClinicalProfessional,
            patientId: null,
            createdByUserId: null,
            cancellationToken);
    }

    public async Task<Result<User>> Handle(
        CreateManagedUserCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Role))
        {
            return Result<User>.Failure(
                IamErrors.InvalidUserData("Role is required."),
                IamError.InvalidUserData);
        }

        var trimmedRole = command.Role.Trim();
        if (int.TryParse(trimmedRole, out _))
        {
            return Result<User>.Failure(
                IamErrors.InvalidUserData("Role must be Patient or Technician."),
                IamError.InvalidUserData);
        }

        if (IsDisallowedProvisioningRole(trimmedRole))
        {
            return Result<User>.Failure(
                IamErrors.PrivilegeEscalation("Clinical provisioning only allows Patient or Technician accounts."),
                IamError.PrivilegeEscalationForbidden);
        }

        if (!Enum.TryParse<ERole>(trimmedRole, ignoreCase: true, out var targetRole) || !Enum.IsDefined(targetRole))
        {
            return Result<User>.Failure(
                IamErrors.InvalidUserData("Role must be Patient or Technician."),
                IamError.InvalidUserData);
        }

        if (targetRole is not (ERole.Patient or ERole.Technician))
        {
            return Result<User>.Failure(
                IamErrors.PrivilegeEscalation("Clinical provisioning only allows Patient or Technician accounts."),
                IamError.PrivilegeEscalationForbidden);
        }

        if (targetRole == ERole.Technician && command.PatientId.HasValue)
        {
            return Result<User>.Failure(
                IamErrors.InvalidUserData("PatientId cannot be assigned to a Technician account."),
                IamError.InvalidUserData);
        }

        if (targetRole == ERole.Patient && command.PatientId.HasValue)
        {
            if (command.PatientId.Value <= 0)
            {
                return Result<User>.Failure(
                    IamErrors.InvalidUserData("PatientId must be a positive integer."),
                    IamError.InvalidUserData);
            }

            var patientExists = await externalPatientService.ExistsPatientByIdAsync(
                command.PatientId.Value,
                cancellationToken);
            if (!patientExists)
            {
                return Result<User>.Failure(
                    IamErrors.PatientNotFound,
                    IamError.PatientNotFound);
            }

            if (command.CreatedByUserId.HasValue)
            {
                var ownerId = await externalPatientService.FetchClinicalProfessionalIdByPatientIdAsync(
                    command.PatientId.Value,
                    cancellationToken);
                if (ownerId != command.CreatedByUserId.Value)
                {
                    return Result<User>.Failure(
                        IamErrors.PrivilegeEscalation("You can only link patient accounts to patients registered under your clinic."),
                        IamError.PrivilegeEscalationForbidden);
                }
            }
        }

        return await CreateUserInternalAsync(
            command.Username,
            command.Password,
            command.FullName,
            command.Email,
            targetRole,
            command.PatientId,
            command.CreatedByUserId,
            cancellationToken);
    }

    public async Task<Result<User>> Handle(
        UpdateUserStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.TargetUserId <= 0)
        {
            return Result<User>.Failure(
                IamErrors.InvalidUserData("User id must be greater than zero."),
                IamError.InvalidUserData);
        }

        var user = await userRepository.FindByIdAsync(new UserId(command.TargetUserId), cancellationToken);
        if (user is null)
        {
            return Result<User>.Failure(IamErrors.UserNotFound, IamError.UserNotFound);
        }

        if (user.Id.Value == command.RequestingClinicianId ||
            user.Role is not (ERole.Patient or ERole.Technician) ||
            user.CreatedByUserId != command.RequestingClinicianId)
        {
            return Result<User>.Failure(
                IamErrors.PrivilegeEscalation("You can only change the status of Patient or Technician accounts created by your clinic."),
                IamError.PrivilegeEscalationForbidden);
        }

        if (command.IsActive)
            user.Activate();
        else
            user.Deactivate();

        userRepository.Update(user);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<User>.Success(user);
    }

    public async Task<Result<bool>> Handle(
        DeleteManagedUserCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.TargetUserId <= 0)
        {
            return Result<bool>.Failure(
                IamErrors.InvalidUserData("User id must be greater than zero."),
                IamError.InvalidUserData);
        }

        var user = await userRepository.FindByIdAsync(new UserId(command.TargetUserId), cancellationToken);
        if (user is null)
        {
            return Result<bool>.Failure(IamErrors.UserNotFound, IamError.UserNotFound);
        }

        if (user.Id.Value == command.RequestingClinicianId ||
            user.Role is not (ERole.Patient or ERole.Technician) ||
            user.CreatedByUserId != command.RequestingClinicianId)
        {
            return Result<bool>.Failure(
                IamErrors.PrivilegeEscalation("You can only delete Patient or Technician accounts created by your clinic."),
                IamError.PrivilegeEscalationForbidden);
        }

        userRepository.Remove(user);
        await unitOfWork.CompleteAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    private async Task<Result<User>> CreateUserInternalAsync(
        string username,
        string password,
        string fullName,
        string email,
        ERole role,
        int? patientId,
        int? createdByUserId,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateCredentialsAndProfile(username, password, fullName, email);
        if (validationError is not null)
        {
            return Result<User>.Failure(
                IamErrors.InvalidUserData(validationError),
                IamError.InvalidUserData);
        }

        var trimmedUsername = username.Trim();
        var trimmedFullName = fullName.Trim();
        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByUsernameAsync(trimmedUsername, cancellationToken))
        {
            return Result<User>.Failure(
                IamErrors.UsernameAlreadyTaken,
                IamError.UsernameAlreadyTaken);
        }

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            return Result<User>.Failure(
                IamErrors.EmailAlreadyTaken,
                IamError.EmailAlreadyTaken);
        }

        var passwordHash = hashingService.HashPassword(password);
        var user = new User(trimmedUsername, trimmedFullName, normalizedEmail, passwordHash, role, patientId, createdByUserId);

        try
        {
            await userRepository.AddAsync(user, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            var detail = ex.InnerException?.Message ?? ex.Message;
            if (detail.Contains("email", StringComparison.OrdinalIgnoreCase))
            {
                return Result<User>.Failure(IamErrors.EmailAlreadyTaken, IamError.EmailAlreadyTaken);
            }

            return Result<User>.Failure(IamErrors.UsernameAlreadyTaken, IamError.UsernameAlreadyTaken);
        }

        await mediator.PublishAsync(
            new UserRegisteredEvent(user.Id, user.Username, user.Role),
            cancellationToken);

        return Result<User>.Success(user);
    }

    private static string? ValidateCredentialsAndProfile(
        string? username,
        string? password,
        string? fullName,
        string? email)
    {
        if (string.IsNullOrWhiteSpace(username))
            return "Username is required.";

        var trimmedUsername = username.Trim();
        if (trimmedUsername.Length is < MinUsernameLength or > MaxUsernameLength)
            return $"Username must be between {MinUsernameLength} and {MaxUsernameLength} characters.";

        if (!UsernameRegex().IsMatch(trimmedUsername))
            return "Username may only contain letters, digits, dots, underscores, and hyphens.";

        if (string.IsNullOrEmpty(password))
            return "Password is required.";

        if (password.Length is < MinPasswordLength or > MaxPasswordLength)
            return $"Password must be between {MinPasswordLength} and {MaxPasswordLength} characters.";

        if (!password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
            return "Password must contain at least one uppercase letter, one lowercase letter, and one digit.";

        if (string.IsNullOrWhiteSpace(fullName))
            return "Full name is required.";

        var trimmedFullName = fullName.Trim();
        if (trimmedFullName.Length is < MinFullNameLength or > MaxFullNameLength)
            return $"Full name must be between {MinFullNameLength} and {MaxFullNameLength} characters.";

        if (string.IsNullOrWhiteSpace(email))
            return "Email is required.";

        var trimmedEmail = email.Trim();
        if (trimmedEmail.Length > MaxEmailLength)
            return $"Email must not exceed {MaxEmailLength} characters.";

        if (trimmedEmail.Any(char.IsWhiteSpace) ||
            !MailAddress.TryCreate(trimmedEmail, out var mailAddress) ||
            !string.Equals(mailAddress.Address, trimmedEmail, StringComparison.OrdinalIgnoreCase) ||
            !mailAddress.Host.Contains('.'))
        {
            return "Email format is invalid.";
        }

        return null;
    }

    private static bool IsDisallowedProvisioningRole(string role) =>
        string.Equals(role, nameof(ERole.ClinicalProfessional), StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "Administrador", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase);

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        if (exception.IsDuplicateKeyViolation())
            return true;

        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (string.Equals(current.GetType().Name, "SqliteException", StringComparison.Ordinal))
            {
                var errorCodeProp = current.GetType().GetProperty("SqliteErrorCode");
                if (errorCodeProp?.GetValue(current) is int sqliteCode && sqliteCode == 19)
                    return true;
            }
        }

        return false;
    }
}
