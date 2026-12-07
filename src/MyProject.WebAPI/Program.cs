using MyProject.Application;
using MyProject.Infrastructure;
using MyProject.Infrastructure.Persistence;
using MyProject.WebAPI.Extensions;
using Serilog;

// Minimal console logger so failures during startup (bad config, missing secrets) are visible.
// It is replaced by the configuration-driven logger once the host is built.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddSerilog((services, logger) => logger
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // Composition root: each layer registers its own services.
    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration)
        .AddWebApi(builder.Configuration);

    var app = builder.Build();

    await app.InitialiseDatabaseAsync();

    app.UseWebApi();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    // HostAbortedException is thrown on purpose by tooling such as 'dotnet ef'.
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}
