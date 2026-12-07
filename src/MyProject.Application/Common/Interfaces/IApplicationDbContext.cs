using Microsoft.EntityFrameworkCore;
#if (IncludeSample)
using MyProject.Domain.Entities;
#endif

namespace MyProject.Application.Common.Interfaces;

/// <summary>
/// Read-side access to the database for query handlers (projection, filtering, paging).
/// Writes go through <see cref="Domain.Interfaces.IRepository{TEntity}"/> and
/// <see cref="Domain.Interfaces.IUnitOfWork"/>.
/// </summary>
/// <remarks>Add one <see cref="DbSet{TEntity}"/> per aggregate you need to query.</remarks>
public interface IApplicationDbContext
{
#if (IncludeSample)
    DbSet<Product> Products { get; }
#endif
}
