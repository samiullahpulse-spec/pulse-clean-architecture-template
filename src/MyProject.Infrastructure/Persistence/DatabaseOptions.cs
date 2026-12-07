using System.ComponentModel.DataAnnotations;

namespace MyProject.Infrastructure.Persistence;

/// <summary>Strongly typed "Database" configuration section.</summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    /// <summary>Name of the connection string in "ConnectionStrings".</summary>
    [Required]
    public string ConnectionStringName { get; init; } = "DefaultConnection";

    /// <summary>Retries for transient SQL errors. 0 disables the retrying execution strategy.</summary>
    [Range(0, 10)]
    public int MaxRetryCount { get; init; } = 3;

    [Range(1, 600)]
    public int CommandTimeoutSeconds { get; init; } = 30;

    /// <summary>Logs parameter values. Development only — never enable in production.</summary>
    public bool EnableSensitiveDataLogging { get; init; }

    public bool EnableDetailedErrors { get; init; }

    /// <summary>What to do with the schema at startup.</summary>
    public DatabaseInitializationStrategy InitializationStrategy { get; init; } = DatabaseInitializationStrategy.None;

    /// <summary>Seed roles (and optional admin user) at startup.</summary>
    public bool SeedOnStartup { get; init; } = true;
}

public enum DatabaseInitializationStrategy
{
    /// <summary>Do nothing — migrations are applied by the deployment pipeline (recommended for production).</summary>
    None,

    /// <summary>Apply pending EF Core migrations at startup (convenient for development).</summary>
    Migrate,

    /// <summary>Create the schema from the model without migrations (tests / throw-away databases).</summary>
    EnsureCreated,
}
