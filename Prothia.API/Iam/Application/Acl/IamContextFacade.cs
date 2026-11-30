using Prothia.API.Iam.Application.QueryServices;
using Prothia.API.Iam.Domain.Model.Queries;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Iam.Interfaces.Acl;

namespace Prothia.API.Iam.Application.Acl;

public class IamContextFacade(IUserQueryService userQueryService) : IIamContextFacade
{
    public async Task<int> FetchUserIdByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = await userQueryService.Handle(new GetUserByUsernameQuery(username), cancellationToken);
        return user?.Id.Value ?? 0;
    }

    public async Task<string> FetchUsernameByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        if (userId <= 0) return string.Empty;
        var user = await userQueryService.Handle(new GetUserByIdQuery(new UserId(userId)), cancellationToken);
        return user?.Username ?? string.Empty;
    }

    public async Task<bool> ExistsUserByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        if (userId <= 0) return false;
        var user = await userQueryService.Handle(new GetUserByIdQuery(new UserId(userId)), cancellationToken);
        return user is not null;
    }
}
