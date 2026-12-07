using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using MyProject.Application.Common.Interfaces;

namespace MyProject.Application.Common.Behaviors;

/// <summary>
/// Logs every request with its duration and warns about slow ones.
/// Request payloads are NOT logged on purpose (they may contain passwords or PII).
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger,
    ICurrentUserService currentUser)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const int SlowRequestThresholdMs = 500;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = currentUser.UserId ?? "anonymous";

        logger.LogDebug("Handling {RequestName} for user {UserId}", requestName, userId);

        var start = Stopwatch.GetTimestamp();
        var response = await next(cancellationToken);
        var elapsedMs = (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds;

        if (elapsedMs > SlowRequestThresholdMs)
        {
            logger.LogWarning(
                "Slow request {RequestName} took {ElapsedMs} ms for user {UserId}",
                requestName,
                elapsedMs,
                userId);
        }
        else
        {
            logger.LogInformation("Handled {RequestName} in {ElapsedMs} ms", requestName, elapsedMs);
        }

        return response;
    }
}
