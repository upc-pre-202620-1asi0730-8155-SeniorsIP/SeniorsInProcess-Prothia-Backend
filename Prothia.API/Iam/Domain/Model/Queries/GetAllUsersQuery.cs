using Prothia.API.Iam.Domain.Model.ValueObjects;

namespace Prothia.API.Iam.Domain.Model.Queries;

public record GetAllUsersQuery(ERole? Role = null, int? ClinicOwnerUserId = null);
