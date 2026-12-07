using System.Diagnostics;
using System.Text.Json.Serialization;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyProject.Application.Common.Models;
using MyProject.Application.Common.Security;
using MyProject.WebAPI.Configurations;
using MyProject.WebAPI.Middleware;

namespace MyProject.WebAPI.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers presentation-layer services: MVC, versioning, authorization, CORS and Swagger.</summary>
    public static IServiceCollection AddWebApi(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddControllers(options =>
            {
                // FluentValidation is the single source of input validation.
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            })
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.ConfigureHttpJsonOptions(options =>
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = CreateInvalidModelStateResponse);

        services.AddApiVersioningWithExplorer();

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.AdministratorOnly, policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(Roles.Administrator));

        // One policy per configured project ("Project:QC", ...): users assigned to the project, or administrators.
        services.AddOptions<AuthorizationOptions>()
            .Configure<IOptions<ProjectAccessOptions>>((authorization, projects) =>
            {
                foreach (var project in projects.Value.Projects)
                {
                    authorization.AddPolicy(ProjectAccess.PolicyFor(project), policy => policy
                        .RequireAuthenticatedUser()
                        .RequireAssertion(context =>
                            context.User.IsInRole(Roles.Administrator) ||
                            context.User.HasClaim(ProjectAccess.ClaimType, project)));
                }
            });

        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationResultHandler>();

        services.AddCorsFromConfiguration(configuration);
        services.AddSwagger(configuration);

        return services;
    }

    private static void AddApiVersioningWithExplorer(this IServiceCollection services)
    {
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ReportApiVersions = true; // api-supported-versions response header
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV"; // v1, v1.1, v2 ...
                options.SubstituteApiVersionInUrl = true;
            });
    }

    private static void AddCorsFromConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CorsSettings>().Bind(configuration.GetSection(CorsSettings.SectionName));

        services.AddCors();
        services.AddOptions<CorsOptions>()
            .Configure<IOptions<CorsSettings>>((options, settings) =>
                options.AddPolicy(CorsSettings.PolicyName, policy => policy
                    .WithOrigins(settings.Value.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .WithExposedHeaders(CorrelationIdMiddleware.HeaderName)));
    }

    private static void AddSwagger(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SwaggerSettings>().Bind(configuration.GetSection(SwaggerSettings.SectionName));
        services.AddSwaggerGen();
        services.ConfigureOptions<ConfigureSwaggerOptions>();
    }

    private static BadRequestObjectResult CreateInvalidModelStateResponse(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "The value is invalid." : e.ErrorMessage)
                    .ToArray());

        var traceId = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

        return new BadRequestObjectResult(
            ApiResponse.Fail("One or more validation errors occurred.", errors, traceId));
    }
}
