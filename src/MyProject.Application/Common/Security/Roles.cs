namespace MyProject.Application.Common.Security;

/// <summary>Application role names. Seeded at startup.</summary>
public static class Roles
{
    public const string Administrator = nameof(Administrator);
    public const string User = nameof(User);

    public static readonly IReadOnlyList<string> All = [Administrator, User];
}
