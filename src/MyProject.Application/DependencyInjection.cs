using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MyProject.Application.Common.Behaviors;

namespace MyProject.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers MediatR handlers, pipeline behaviors and validators from this assembly.
    /// New features are picked up automatically — no registration changes needed.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            // Order matters: outermost first.
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(TransactionBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        return services;
    }
}
