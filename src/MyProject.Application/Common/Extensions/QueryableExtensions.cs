using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MyProject.Application.Common.Models;

namespace MyProject.Application.Common.Extensions;

public static class QueryableExtensions
{
    /// <summary>Executes a COUNT and a page query and returns a <see cref="PagedResult{T}"/>.</summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> source,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await source.CountAsync(cancellationToken);

        var items = totalCount == 0
            ? []
            : await source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, totalCount, pageNumber, pageSize);
    }

    /// <summary>
    /// Applies sorting from a whitelist of sortable fields. User input never reaches
    /// reflection or dynamic LINQ — unknown keys fall back to <paramref name="defaultSort"/>.
    /// </summary>
    public static IOrderedQueryable<T> ApplySorting<T>(
        this IQueryable<T> source,
        string? sortBy,
        bool descending,
        IReadOnlyDictionary<string, Expression<Func<T, object>>> sortableFields,
        Expression<Func<T, object>> defaultSort)
    {
        var keySelector = !string.IsNullOrWhiteSpace(sortBy) && sortableFields.TryGetValue(sortBy, out var selector)
            ? selector
            : defaultSort;

        return descending ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);
    }
}
