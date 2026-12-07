namespace MyProject.WebAPI.Configurations;

/// <summary>"Swagger" configuration section.</summary>
public sealed class SwaggerSettings
{
    public const string SectionName = "Swagger";

    /// <summary>Expose Swagger JSON and UI. Enabled in Development by default.</summary>
    public bool Enabled { get; init; }

    public string Title { get; init; } = "MyProject API";
}

/// <summary>"Cors" configuration section.</summary>
public sealed class CorsSettings
{
    public const string SectionName = "Cors";
    public const string PolicyName = "DefaultCorsPolicy";

    /// <summary>Origins allowed to call the API from a browser. Empty = no cross-origin access.</summary>
    public string[] AllowedOrigins { get; init; } = [];
}
