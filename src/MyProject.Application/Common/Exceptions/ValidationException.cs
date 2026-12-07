using FluentValidation.Results;

namespace MyProject.Application.Common.Exceptions;

/// <summary>
/// One or more input validation rules failed. Mapped to HTTP 400 with a per-field error map.
/// </summary>
public sealed class ValidationException : Exception
{
    private const string DefaultMessage = "One or more validation errors occurred.";

    public ValidationException()
        : base(DefaultMessage)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.Distinct().ToArray());
    }

    public ValidationException(string propertyName, IEnumerable<string> errors)
        : this()
    {
        Errors = new Dictionary<string, string[]> { [propertyName] = errors.ToArray() };
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
