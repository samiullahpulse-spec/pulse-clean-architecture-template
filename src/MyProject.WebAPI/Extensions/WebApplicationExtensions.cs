using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MyProject.WebAPI.Configurations;
using MyProject.WebAPI.Middleware;
using Serilog;

namespace MyProject.WebAPI.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>Configures the HTTP pipeline. Order matters — see comments.</summary>
    public static WebApplication UseWebApi(this WebApplication app)
    {
        // 1. Correlation id first so every later log line carries it.
        app.UseMiddleware<CorrelationIdMiddleware>();

        // 2. One structured log line per request (method, path, status, elapsed).
        app.UseSerilogRequestLogging(options =>
            options.EnrichDiagnosticContext = (diagnostics, http) =>
                diagnostics.Set("UserId", http.User.FindFirst("sub")?.Value ?? "anonymous"));

        // 3. Exception handling wraps everything below it.
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        if (app.Services.GetRequiredService<IOptions<SwaggerSettings>>().Value.Enabled)
        {
            app.UseSwaggerWithVersions();
        }

        app.UseCors(CorsSettings.PolicyName);
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthCheckEndpoints();

        return app;
    }

    private static void UseSwaggerWithVersions(this WebApplication app)
    {
        var versions = app.Services.GetRequiredService<IApiVersionDescriptionProvider>().ApiVersionDescriptions;
        var title = app.Services.GetRequiredService<IOptions<SwaggerSettings>>().Value.Title;

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.DocumentTitle = title;
            foreach (var description in versions.Reverse()) // newest first
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant());
            }
        });
    }

    private static void MapHealthCheckEndpoints(this WebApplication app)
    {
        // Liveness: the process is up. Runs no checks, so a DB outage does not restart the pod.
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = HealthCheckResponseWriter.WriteAsync,
        });

        // Readiness: dependencies (database, ...) are reachable. Tag checks with "ready".
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = HealthCheckResponseWriter.WriteAsync,
        });
    }
}
