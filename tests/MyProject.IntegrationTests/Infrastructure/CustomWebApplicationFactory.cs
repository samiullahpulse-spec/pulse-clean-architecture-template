using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MyProject.Application.Common.Security;
using MyProject.Infrastructure.Persistence.Context;

namespace MyProject.IntegrationTests.Infrastructure;

/// <summary>
/// Boots the real API in memory with:
/// <list type="bullet">
/// <item>a private in-memory SQLite database per factory (no SQL Server needed),</item>
/// <item>a test JWT signing key (test-only value, never used outside tests),</item>
/// <item>a header-driven test authentication scheme next to the real JWT bearer scheme.</item>
/// </list>
/// </summary>
public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public const string TestJwtSigningKey = "integration-tests-only-signing-key-0123456789";
    private const string TestOrJwtScheme = "TestOrJwt";

    /// <summary>Projects configured for these tests, whatever appsettings.json says.</summary>
    public static readonly string[] Projects = ["QC", "LDA"];

    private readonly string _connectionString = $"DataSource=file:{Guid.NewGuid():N}?mode=memory&cache=shared";

    // Shared-cache in-memory SQLite lives as long as at least one connection is open.
    private readonly SqliteConnection _keepAliveConnection;

    public CustomWebApplicationFactory()
    {
        _keepAliveConnection = new SqliteConnection(_connectionString);
        _keepAliveConnection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString);
        builder.UseSetting("Jwt:SecretKey", TestJwtSigningKey);
        builder.UseSetting("Database:InitializationStrategy", "EnsureCreated");
        builder.UseSetting("Database:MaxRetryCount", "0");
        builder.UseSetting("Serilog:MinimumLevel:Default", "Warning");

        builder.ConfigureTestServices(services =>
        {
            // Tests decide the projects themselves, whatever appsettings.json says.
            services.PostConfigure<ProjectAccessOptions>(options => options.Projects = Projects);
        });

        builder.ConfigureTestServices(services =>
        {
            // Swap SQL Server for SQLite, keeping the app's interceptors (audit, soft delete, domain events).
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>((sp, options) => options
                .UseSqlite(_connectionString)
                .AddInterceptors(sp.GetServices<ISaveChangesInterceptor>()));

            // Requests carrying the test header authenticate via TestAuthHandler, all others via real JWT.
            services
                .AddAuthentication(options =>
                {
                    options.DefaultScheme = TestOrJwtScheme;
                    options.DefaultAuthenticateScheme = TestOrJwtScheme;
                    options.DefaultChallengeScheme = TestOrJwtScheme;
                    options.DefaultForbidScheme = TestOrJwtScheme;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { })
                .AddPolicyScheme(TestOrJwtScheme, TestOrJwtScheme, options =>
                    options.ForwardDefaultSelector = context =>
                        context.Request.Headers.ContainsKey(TestAuthHandler.UserIdHeader)
                            ? TestAuthHandler.SchemeName
                            : JwtBearerDefaults.AuthenticationScheme);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _keepAliveConnection.Dispose();
        }
    }
}
