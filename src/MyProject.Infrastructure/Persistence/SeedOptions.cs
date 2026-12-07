namespace MyProject.Infrastructure.Persistence;

/// <summary>
/// Optional "Seed" configuration. When both values are set, an administrator account is
/// created at startup. Provide them through user-secrets or environment variables only.
/// </summary>
public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public string? AdminEmail { get; init; }

    public string? AdminPassword { get; init; }
}
