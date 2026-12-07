using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MyProject.Domain.Common;

namespace MyProject.Infrastructure.Persistence.Context;

internal static class ModelBuilderExtensions
{
    /// <summary>Name of the soft-delete query filter. Bypass with <c>IgnoreQueryFilters([SoftDeleteFilter])</c>.</summary>
    public const string SoftDeleteFilter = "SoftDelete";

    /// <summary>
    /// Adds <c>WHERE IsDeleted = 0</c> to every entity implementing <see cref="ISoftDelete"/>,
    /// so new soft-deletable entities need no extra configuration.
    /// </summary>
    public static void ApplySoftDeleteQueryFilters(this ModelBuilder builder)
    {
        var softDeleteTypes = builder.Model.GetEntityTypes()
            .Where(t => typeof(ISoftDelete).IsAssignableFrom(t.ClrType) && t.BaseType is null)
            .Select(t => t.ClrType)
            .ToList();

        foreach (var clrType in softDeleteTypes)
        {
            var parameter = Expression.Parameter(clrType, "e");
            var body = Expression.Not(Expression.Property(parameter, nameof(ISoftDelete.IsDeleted)));

            builder.Entity(clrType).HasQueryFilter(SoftDeleteFilter, Expression.Lambda(body, parameter));
        }
    }
}
