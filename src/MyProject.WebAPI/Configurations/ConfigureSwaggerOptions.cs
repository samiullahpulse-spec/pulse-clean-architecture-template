using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using MyProject.WebAPI.Filters;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MyProject.WebAPI.Configurations;

/// <summary>
/// Builds one Swagger document per API version and wires up JWT bearer authentication
/// in the Swagger UI ("Authorize" button).
/// </summary>
public sealed class ConfigureSwaggerOptions(
    IApiVersionDescriptionProvider versionProvider,
    IOptions<SwaggerSettings> settings) : IConfigureOptions<SwaggerGenOptions>
{
    private const string BearerScheme = "Bearer";

    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in versionProvider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = settings.Value.Title,
                Version = description.ApiVersion.ToString(),
                Description = description.IsDeprecated ? "This API version has been deprecated." : null,
            });
        }

        options.AddSecurityDefinition(BearerScheme, new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Paste the access token returned by POST /api/v1/auth/login.",
        });

        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(BearerScheme, document)] = [],
        });

        options.OperationFilter<SwaggerDefaultValuesOperationFilter>();

        var xmlFile = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
        if (File.Exists(xmlFile))
        {
            options.IncludeXmlComments(xmlFile);
        }
    }
}
