using Prothia.API.Iam.Domain.Model.Aggregates;
using Prothia.API.Iam.Domain.Model.Commands;
using Prothia.API.Shared.Application.Model;

namespace Prothia.API.Iam.Application.CommandServices;

public interface IUserCommandService
{
    Task<Result<(User user, string token)>> Handle(SignInCommand command, CancellationToken cancellationToken = default);
    Task<Result<User>> Handle(SignUpCommand command, CancellationToken cancellationToken = default);
    Task<Result<User>> Handle(CreateManagedUserCommand command, CancellationToken cancellationToken = default);
    Task<Result<User>> Handle(UpdateUserStatusCommand command, CancellationToken cancellationToken = default);
    Task<Result<bool>> Handle(DeleteManagedUserCommand command, CancellationToken cancellationToken = default);
}
