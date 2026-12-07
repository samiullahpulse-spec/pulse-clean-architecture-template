namespace MyProject.Application.Common.Models;

/// <summary>Outcome of an operation that can fail without it being exceptional (e.g. identity operations).</summary>
public sealed class Result
{
    private Result(bool succeeded, IEnumerable<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors.ToArray();
    }

    public bool Succeeded { get; }

    public IReadOnlyList<string> Errors { get; }

    public static Result Success() => new(true, []);

    public static Result Failure(IEnumerable<string> errors) => new(false, errors);
}
