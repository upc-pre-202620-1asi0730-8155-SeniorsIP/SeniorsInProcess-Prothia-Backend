using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.ExceptionServices;
using Microsoft.EntityFrameworkCore;
using Prothia.API.Shared.Domain.Repositories;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Base repository for all repositories
/// </summary>
/// <typeparam name="TEntity">
///     The entity type for the repository
/// </typeparam>
public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    protected readonly AppDbContext Context;

    protected BaseRepository(AppDbContext context)
    {
        Context = context;
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
    }

    public virtual async Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>().FindAsync([ToKeyValue(id)], cancellationToken);
    }

    /// <summary>
    ///     Converts an integer id into the CLR type of the entity's primary key (e.g. a strongly typed id).
    /// </summary>
    private object ToKeyValue(int id)
    {
        var keyType = Context.Model.FindEntityType(typeof(TEntity))!.FindPrimaryKey()!.Properties[0].ClrType;
        if (keyType == typeof(int))
            return id;

        try
        {
            return Activator.CreateInstance(keyType, id)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            // Re-throw the original domain validation exception (e.g., ArgumentOutOfRangeException) without the reflection wrapper.
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }

    /// <inheritdoc />
    public virtual async Task<TEntity?> FindByIdAsNoTrackingAsync(int id, CancellationToken cancellationToken = default)
    {
        var keyProperty = Context.Model.FindEntityType(typeof(TEntity))!.FindPrimaryKey()!.Properties[0];
        var keyValue = ToKeyValue(id);

        if (keyProperty.ClrType == typeof(int))
        {
            return await Context.Set<TEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => EF.Property<int>(e, keyProperty.Name) == (int)keyValue, cancellationToken);
        }

        // Build an expression tree (e => e.<Key> == keyValue) so EF Core can translate strongly-typed ID value converters to SQL.
        var parameter = Expression.Parameter(typeof(TEntity), "e");
        var property = Expression.Property(parameter, keyProperty.Name);
        var constant = Expression.Constant(keyValue, keyProperty.ClrType);
        var predicate = Expression.Lambda<Func<TEntity, bool>>(
            Expression.Equal(property, constant),
            parameter);

        return await Context.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        Context.Set<TEntity>().Update(entity);
    }

    public void Remove(TEntity entity)
    {
        Context.Set<TEntity>().Remove(entity);
    }

    public virtual async Task<IEnumerable<TEntity>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>().ToListAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<TEntity>> ListAsNoTrackingAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
