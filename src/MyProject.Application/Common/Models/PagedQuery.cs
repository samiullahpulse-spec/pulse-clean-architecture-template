namespace MyProject.Application.Common.Models;

/// <summary>
/// Base for list queries: paging, free-text search and sorting.
/// Derive a feature query from it and add feature-specific filters.
/// </summary>
public abstract record PagedQuery
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    /// <summary>1-based page number.</summary>
    public int PageNumber { get; init; } = 1;

    /// <summary>Items per page (1–100).</summary>
    public int PageSize { get; init; } = DefaultPageSize;

    /// <summary>Optional free-text filter.</summary>
    public string? SearchTerm { get; init; }

    /// <summary>Field to sort by; allowed values are defined per query.</summary>
    public string? SortBy { get; init; }

    public bool SortDescending { get; init; }
}
