using Prothia.API.Iam.Domain.Model.Aggregates;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Shared.Domain.Repositories;

namespace Prothia.API.Iam.Domain.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> FindByUsernameAsNoTrackingAsync(string username, CancellationToken cancellationToken = default);
    Task<User?> FindByIdAsync(UserId id, CancellationToken cancellationToken = default);
    Task<User?> FindByIdAsNoTrackingAsync(UserId id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> ListByRoleAsNoTrackingAsync(ERole? role, int? clinicOwnerUserId = null, CancellationToken cancellationToken = default);
}
