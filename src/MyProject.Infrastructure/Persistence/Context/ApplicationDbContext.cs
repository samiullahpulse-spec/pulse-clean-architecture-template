using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyProject.Application.Common.Interfaces;
#if (IncludeSample)
using MyProject.Domain.Entities;
#endif
using MyProject.Infrastructure.Identity;

namespace MyProject.Infrastructure.Persistence.Context;

/// <summary>
/// EF Core context for the application and ASP.NET Core Identity tables.
/// Entity mappings live in <c>Persistence/Configurations</c> and are discovered automatically.
/// </summary>
public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options), IApplicationDbContext
{
#if (IncludeSample)
    public DbSet<Product> Products => Set<Product>();
#endif

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        builder.ApplySoftDeleteQueryFilters();
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }
}
