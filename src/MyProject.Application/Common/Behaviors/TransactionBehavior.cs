using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Domain.Interfaces;

namespace MyProject.Application.Common.Behaviors;

/// <summary>
/// Wraps requests marked with <see cref="ITransactionalRequest"/> in a database transaction.
/// All other requests pass straight through, so there is no cost for queries or simple commands.
/// </summary>
public sealed class TransactionBehavior<TRequest, TResponse>(IUnitOfWork unitOfWork)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ITransactionalRequest)
        {
            return await next(cancellationToken);
        }

        return await unitOfWork.ExecuteInTransactionAsync(ct => next(ct), cancellationToken);
    }
}
