using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.Common.Security;
using MyProject.Domain.Interfaces;
using MyProject.Infrastructure.Identity;
using MyProject.Infrastructure.Persistence;
using MyProject.Infrastructure.Persistence.Context;
using MyProject.Infrastructure.Persistence.Interceptors;
using MyProject.Infrastructure.Persistence.Repositories;
using MyProject.Infrastructure.Services;

namespace MyProject.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence, identity, JWT authentication, infrastructure services and the
    /// database health check. All configuration is read lazily through the Options pattern,
    /// so tests and environments can override any value.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services
            .AddPersistence(configuration)
            .AddIdentityAndJwt(configuration);

        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>("database", tags: ["ready"]);

        return services;
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<SeedOptions>()
            .Bind(configuration.GetSection(SeedOptions.SectionName));

        // Order matters: domain-event handlers may add entities that must then be audited.
        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var db = sp.GetRequiredService<IOptions<DatabaseOptions>>().Value;
            var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString(db.ConnectionStringName);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Connection string '{db.ConnectionStringName}' is not configured. " +
                    $"Set 'ConnectionStrings:{db.ConnectionStringName}' via user-secrets or environment variables.");
            }

            options.UseSqlServer(connectionString, sql =>
            {
                sql.CommandTimeout(db.CommandTimeoutSeconds);
                if (db.MaxRetryCount > 0)
                {
                    sql.EnableRetryOnFailure(db.MaxRetryCount);
                }
            });

            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.EnableSensitiveDataLogging(db.EnableSensitiveDataLogging);
            options.EnableDetailedErrors(db.EnableDetailedErrors);
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ApplicationDbContextInitialiser>();

        return services;
    }

    private static IServiceCollection AddIdentityAndJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Identity *core*: user/role stores and password hashing, without cookie authentication.
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddOptions<RegistrationOptions>()
            .Bind(configuration.GetSection(RegistrationOptions.SectionName))
            .Validate(
                options => options.UserTypes.All(type =>
                    !string.IsNullOrWhiteSpace(type) &&
                    !Roles.All.Contains(type, StringComparer.OrdinalIgnoreCase)),
                "Registration:UserTypes must not contain empty values or built-in roles (Administrator, User): " +
                "anyone could register with them.")
            .ValidateOnStart();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        // Configure the bearer handler from validated JwtOptions (resolved lazily).
        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                options.MapInboundClaims = false; // keep "sub", "role", ... as issued
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = JwtRegisteredClaimNames.Name,
                    RoleClaimType = JwtTokenService.RoleClaimType,
                };
            });

        return services;
    }
}
