namespace Prothia.API.Iam.Domain.Model.Commands;

public record UpdateUserStatusCommand(int TargetUserId, bool IsActive, int RequestingClinicianId);
