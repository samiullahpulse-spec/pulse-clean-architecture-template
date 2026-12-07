namespace MyProject.Application.Common.Security;

/// <summary>Self-registration settings, bound from the "Registration" configuration section.</summary>
public sealed class RegistrationOptions
{
    public const string SectionName = "Registration";

    /// <summary>
    /// User types a person picks when registering (for example RodMain, QC, LDA). Each type is also an
    /// Identity role, so endpoints can be protected with <c>[Authorize(Roles = "QC")]</c>.
    /// Empty (the default) means registration has no user type.
    /// </summary>
    public string[] UserTypes { get; set; } = [];

    /// <summary>Returns the configured spelling of <paramref name="value"/> (case-insensitive), or null if it is not a user type.</summary>
    public string? FindUserType(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : UserTypes.FirstOrDefault(type => string.Equals(type, value.Trim(), StringComparison.OrdinalIgnoreCase));
}
