using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MyProject.WebAPI.Extensions;

/// <summary>Writes health reports as compact JSON (no exception details are exposed).</summary>
public static class HealthCheckResponseWriter
{
    public static Task WriteAsync(HttpContext context, HealthReport report)
    {
        var body = new
        {
            status = report.Status.ToString(),
            totalDurationMs = Math.Round(report.TotalDuration.TotalMilliseconds, 2),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                durationMs = Math.Round(entry.Value.Duration.TotalMilliseconds, 2),
                description = entry.Value.Description,
            }),
        };

        return context.Response.WriteAsJsonAsync(body);
    }
}
