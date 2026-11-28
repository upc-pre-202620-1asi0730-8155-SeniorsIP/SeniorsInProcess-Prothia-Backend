using Prothia.API.Iam.Application.QueryServices;
using Prothia.API.Iam.Domain.Model.Aggregates;
using Prothia.API.Iam.Domain.Model.Queries;
using Prothia.API.Iam.Domain.Repositories;

namespace Prothia.API.Iam.Application.Internal.QueryServices;

public class UserQueryService(IUserRepository userRepository) : IUserQueryService
{
    public async Task<IEnumerable<User>> Handle(GetAllUsersQuery query, CancellationToken cancellationToken = default)
    {
        return await userRepository.ListByRoleAsNoTrackingAsync(query.Role, query.ClinicOwnerUserId, cancellationToken);
    }

    public async Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await userRepository.FindByIdAsNoTrackingAsync(query.Id, cancellationToken);
    }

    public async Task<User?> Handle(GetUserByUsernameQuery query, CancellationToken cancellationToken = default)
    {
        return await userRepository.FindByUsernameAsNoTrackingAsync(query.Username, cancellationToken);
    }
}
