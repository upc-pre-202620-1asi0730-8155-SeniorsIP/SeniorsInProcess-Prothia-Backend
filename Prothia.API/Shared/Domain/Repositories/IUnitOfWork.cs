namespace Prothia.API.Shared.Domain.Repositories;

/// <summary>
///     Coordinates persistence of all tracked changes as a single atomic unit of work.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Commits all pending changes to the underlying data store.</summary>
    Task CompleteAsync(CancellationToken cancellationToken = default);
}