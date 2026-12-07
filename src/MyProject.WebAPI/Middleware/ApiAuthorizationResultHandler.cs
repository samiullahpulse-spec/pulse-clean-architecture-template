using System.Diagnostics;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using MyProject.Application.Common.Models;

namespace MyProject.WebAPI.Middleware;

/// <summary>
/// Gives 401/403 responses produced by the authorization middleware the same
/// <see cref="ApiResponse"/> body as every other error.
/// </summary>
public sealed class ApiAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Challenged)
        {
            await ForEachSchemeAsync(policy, context.ChallengeAsync, () => context.ChallengeAsync());
            await WriteBodyAsync(context, "Authentication is required to access this resource.");
            return;
        }

        if (authorizeResult.Forbidden)
        {
            await ForEachSchemeAsync(policy, context.ForbidAsync, () => context.ForbidAsync());
            await WriteBodyAsync(context, "You do not have permission to access this resource.");
            return;
        }

        await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }

    private static async Task ForEachSchemeAsync(
        AuthorizationPolicy policy,
        Func<string, Task> perScheme,
        Func<Task> defaultScheme)
    {
        if (policy.AuthenticationSchemes.Count == 0)
        {
            await defaultScheme();
            return;
        }

        foreach (var scheme in policy.AuthenticationSchemes)
        {
            await perScheme(scheme);
        }
    }

    private static Task WriteBodyAsync(HttpContext context, string message)
    {
        if (context.Response.HasStarted)
        {
            return Task.CompletedTask;
        }

        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        return context.Response.WriteAsJsonAsync(ApiResponse.Fail(message, traceId: traceId));
    }
}
