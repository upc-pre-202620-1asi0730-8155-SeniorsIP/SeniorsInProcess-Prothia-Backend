namespace Prothia.API.Iam.Domain.Model.Commands;

public record DeleteManagedUserCommand(int TargetUserId, int RequestingClinicianId);
