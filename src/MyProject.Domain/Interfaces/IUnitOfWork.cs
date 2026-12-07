namespace MyProject.Domain.Interfaces;

/// <summary>
/// Commits all changes tracked in the current scope as one unit.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs <paramref name="operation"/> inside a database transaction that is resilient to
    /// transient failures. Use only when one request performs several SaveChanges calls
    /// that must succeed or fail together; a single SaveChanges is already atomic.
    /// </summary>
    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
