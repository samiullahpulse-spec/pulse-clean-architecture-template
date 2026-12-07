using System.Linq.Expressions;
using MyProject.Domain.Common;

namespace MyProject.Domain.Interfaces;

/// <summary>
/// Write-side repository for aggregates. Deliberately small: it loads and persists whole
/// aggregates. Read-side queries project directly from <c>IApplicationDbContext</c>
/// instead of growing this interface with query methods.
/// </summary>
public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Marks a detached entity as modified. Not needed for entities loaded through this repository.</summary>
    void Update(TEntity entity);

    /// <summary>Removes the entity. Soft-delete entities are converted to an update automatically.</summary>
    void Remove(TEntity entity);
}
