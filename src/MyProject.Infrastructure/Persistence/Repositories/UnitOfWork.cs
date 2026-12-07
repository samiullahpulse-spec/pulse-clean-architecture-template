using Microsoft.EntityFrameworkCore;
using MyProject.Domain.Interfaces;
using MyProject.Infrastructure.Persistence.Context;

namespace MyProject.Infrastructure.Persistence.Repositories;

/// <summary>
/// Thin unit of work over the scoped <see cref="ApplicationDbContext"/> (which already
/// tracks all changes of the request).
/// </summary>
public sealed class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        // Already inside a transaction (nested call): join it.
        if (context.Database.CurrentTransaction is not null)
        {
            return await operation(cancellationToken);
        }

        // With EnableRetryOnFailure, user transactions must run through the execution strategy
        // so the whole block is retried as one unit on a transient failure.
        var strategy = context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(
            async ct =>
            {
                await using var transaction = await context.Database.BeginTransactionAsync(ct);
                var result = await operation(ct);
                await transaction.CommitAsync(ct);
                return result;
            },
            cancellationToken);
    }
}
