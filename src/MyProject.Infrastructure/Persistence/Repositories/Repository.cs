using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MyProject.Domain.Common;
using MyProject.Domain.Interfaces;
using MyProject.Infrastructure.Persistence.Context;

namespace MyProject.Infrastructure.Persistence.Repositories;

/// <summary>
/// Generic EF Core repository. Registered as an open generic, so every aggregate gets one
/// for free. Derive from it only when an aggregate needs extra loading logic (e.g. Include).
/// </summary>
public class Repository<TEntity>(ApplicationDbContext context) : IRepository<TEntity>
    where TEntity : BaseEntity
{
    protected ApplicationDbContext Context { get; } = context;

    protected DbSet<TEntity> Set => Context.Set<TEntity>();

    public virtual Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public virtual Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default) =>
        Set.AnyAsync(predicate, cancellationToken);

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        await Set.AddAsync(entity, cancellationToken);

    public virtual void Update(TEntity entity) => Set.Update(entity);

    public virtual void Remove(TEntity entity) => Set.Remove(entity);
}
