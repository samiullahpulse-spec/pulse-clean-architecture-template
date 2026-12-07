using System.Diagnostics;
using MyProject.Application.Common.Exceptions;
using MyProject.Application.Common.Models;
using MyProject.Domain.Common;

namespace MyProject.WebAPI.Middleware;

/// <summary>
/// Converts every unhandled exception into a consistent <see cref="ApiResponse"/> with the
/// right status code. Internal details are only exposed in Development.
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    /// <summary>Non-standard "client closed request" status (nginx convention).</summary>
    private const int ClientClosedRequest = 499;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("Request {Method} {Path} was cancelled by the client", context.Request.Method, context.Request.Path);
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = ClientClosedRequest;
            }
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = Map(exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        else
        {
            logger.LogWarning("{ExceptionType} for {Method} {Path}: {Message}", exception.GetType().Name, context.Request.Method, context.Request.Path, exception.Message);
        }

        if (context.Response.HasStarted)
        {
            // Too late to change the response; let the server abort the connection.
            throw exception;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        await context.Response.WriteAsJsonAsync(ApiResponse.Fail(message, errors, traceId));
    }

    private (int StatusCode, string Message, IReadOnlyDictionary<string, string[]>? Errors) Map(Exception exception) =>
        exception switch
        {
            ValidationException ex => (StatusCodes.Status400BadRequest, ex.Message, ex.Errors),
            NotFoundException ex => (StatusCodes.Status404NotFound, ex.Message, null),
            ConflictException ex => (StatusCodes.Status409Conflict, ex.Message, null),
            UnauthorizedException ex => (StatusCodes.Status401Unauthorized, ex.Message, null),
            ForbiddenAccessException ex => (StatusCodes.Status403Forbidden, ex.Message, null),
            DomainException ex => (StatusCodes.Status422UnprocessableEntity, ex.Message, null),
            BadHttpRequestException ex => (ex.StatusCode, ex.Message, null),
            _ => (
                StatusCodes.Status500InternalServerError,
                environment.IsDevelopment() ? exception.ToString() : "An unexpected error occurred.",
                null),
        };
}
