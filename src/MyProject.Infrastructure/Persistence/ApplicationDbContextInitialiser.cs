using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Security;
using MyProject.Infrastructure.Identity;
using MyProject.Infrastructure.Persistence.Context;

namespace MyProject.Infrastructure.Persistence;

public static class DatabaseInitialisationExtensions
{
    /// <summary>Applies the configured schema strategy and seeds reference data. Call once at startup.</summary>
    public static async Task InitialiseDatabaseAsync(this IHost host, CancellationToken cancellationToken = default)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync(cancellationToken);
        await initialiser.SeedAsync(cancellationToken);
    }
}

public sealed class ApplicationDbContextInitialiser(
    ApplicationDbContext context,
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IOptions<DatabaseOptions> databaseOptions,
    IOptions<SeedOptions> seedOptions,
    IOptions<RegistrationOptions> registrationOptions,
    ILogger<ApplicationDbContextInitialiser> logger)
{
    public async Task InitialiseAsync(CancellationToken cancellationToken = default)
    {
        var strategy = databaseOptions.Value.InitializationStrategy;

        switch (strategy)
        {
            case DatabaseInitializationStrategy.Migrate:
                logger.LogInformation("Applying database migrations");
                await context.Database.MigrateAsync(cancellationToken);
                break;

            case DatabaseInitializationStrategy.EnsureCreated:
                await context.Database.EnsureCreatedAsync(cancellationToken);
                break;

            case DatabaseInitializationStrategy.None:
            default:
                break;
        }
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!databaseOptions.Value.SeedOnStartup)
        {
            return;
        }

        foreach (var role in Roles.All.Concat(registrationOptions.Value.UserTypes))
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Seeded role {Role}", role);
            }
        }

        await SeedAdministratorAsync();
    }

    private async Task SeedAdministratorAsync()
    {
        var seed = seedOptions.Value;
        if (string.IsNullOrWhiteSpace(seed.AdminEmail) || string.IsNullOrWhiteSpace(seed.AdminPassword))
        {
            return;
        }

        if (await userManager.FindByEmailAsync(seed.AdminEmail) is not null)
        {
            return;
        }

        var admin = new ApplicationUser { UserName = seed.AdminEmail, Email = seed.AdminEmail, EmailConfirmed = true };
        var result = await userManager.CreateAsync(admin, seed.AdminPassword);

        if (!result.Succeeded)
        {
            logger.LogWarning(
                "Administrator seeding failed: {Errors}",
                string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRolesAsync(admin, Roles.All);
        logger.LogInformation("Seeded administrator account {Email}", seed.AdminEmail);
    }
}
