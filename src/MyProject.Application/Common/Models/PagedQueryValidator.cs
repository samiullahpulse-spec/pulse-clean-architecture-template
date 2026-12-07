using FluentValidation;

namespace MyProject.Application.Common.Models;

/// <summary>
/// Reusable rules for every <see cref="PagedQuery"/>. Feature validators inherit from it
/// and pass the set of sortable field names.
/// </summary>
public abstract class PagedQueryValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : PagedQuery
{
    protected PagedQueryValidator(IReadOnlyCollection<string> sortableFields)
    {
        RuleFor(q => q.PageNumber).GreaterThanOrEqualTo(1);

        RuleFor(q => q.PageSize).InclusiveBetween(1, PagedQuery.MaxPageSize);

        RuleFor(q => q.SearchTerm).MaximumLength(200);

        RuleFor(q => q.SortBy)
            .Must(sortBy => sortableFields.Contains(sortBy!, StringComparer.OrdinalIgnoreCase))
            .When(q => !string.IsNullOrWhiteSpace(q.SortBy))
            .WithMessage($"SortBy must be one of: {string.Join(", ", sortableFields)}.");
    }
}
