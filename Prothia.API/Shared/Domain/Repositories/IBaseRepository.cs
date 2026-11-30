namespace Prothia.API.Shared.Domain.Repositories;

/// <summary>
///     Base repository interface for common CRUD and query operations.
/// </summary>
/// <typeparam name="TEntity">The entity type for the repository.</typeparam>
public interface IBaseRepository<TEntity>
{
    /// <summary>Stages a new entity for insertion.</summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Finds an entity by primary key with change tracking enabled.</summary>
    Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Finds an entity by primary key without change tracking (for read-only queries).</summary>
    Task<TEntity?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Marks an existing entity as modified.</summary>
    void Update(TEntity entity);

    /// <summary>Stages an entity for deletion.</summary>
    void Remove(TEntity entity);

    /// <summary>Returns all entities with change tracking enabled.</summary>
    Task<IEnumerable<TEntity>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns all entities without change tracking (for read-only queries).</summary>
    Task<IEnumerable<TEntity>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default);
}