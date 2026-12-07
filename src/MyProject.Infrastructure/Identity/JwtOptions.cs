using System.ComponentModel.DataAnnotations;

namespace MyProject.Infrastructure.Identity;

/// <summary>
/// Strongly typed "Jwt" configuration section. <see cref="SecretKey"/> is intentionally empty in
/// appsettings.json: supply it via user-secrets (development) or an environment variable /
/// secret store (production). The app refuses to start without it.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>HMAC-SHA256 signing key, at least 32 characters (256 bits).</summary>
    [Required]
    [MinLength(32)]
    public string SecretKey { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int AccessTokenLifetimeMinutes { get; init; } = 60;
}
