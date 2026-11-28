using System.Text.Json.Serialization;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Model.Aggregates.Internal;

namespace Prothia.API.Iam.Domain.Model.Aggregates;

public partial class User : AggregateRoot
{
    public UserId Id { get; private set; }

    public string Username { get; private set; }

    public string NormalizedUsername { get; private set; }

    public string FullName { get; private set; }

    public string Email { get; private set; }

    [JsonIgnore]
    public string PasswordHash { get; private set; }

    public ERole Role { get; private set; }

    public int? PatientId { get; private set; }

    public int? CreatedByUserId { get; private set; }

    public bool IsActive { get; private set; } = true;

    protected User()
    {
        Username = string.Empty;
        NormalizedUsername = string.Empty;
        FullName = string.Empty;
        Email = string.Empty;
        PasswordHash = string.Empty;
        IsActive = true;
    }

    public User(
        string username,
        string fullName,
        string email,
        string passwordHash,
        ERole role,
        int? patientId = null,
        int? createdByUserId = null)
    {
        var trimmedUsername = username.Trim();
        var trimmedFullName = fullName.Trim();
        var normalizedEmail = email.Trim().ToLowerInvariant();

        Username = trimmedUsername;
        NormalizedUsername = trimmedUsername.ToLowerInvariant();
        FullName = trimmedFullName;
        Email = normalizedEmail;
        PasswordHash = passwordHash;
        Role = role;
        PatientId = role == ERole.Patient ? patientId : null;
        CreatedByUserId = role is ERole.Patient or ERole.Technician ? createdByUserId : null;
        IsActive = true;
    }

    public User UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        return this;
    }

    public User UpdateFullName(string fullName)
    {
        FullName = fullName.Trim();
        return this;
    }

    public User Activate()
    {
        IsActive = true;
        return this;
    }

    public User Deactivate()
    {
        IsActive = false;
        return this;
    }
}
