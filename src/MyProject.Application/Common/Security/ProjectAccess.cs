namespace MyProject.Application.Common.Security;

/// <summary>
/// Projects users can be given access to, bound from the "ProjectAccess" configuration section.
/// Administrators assign users to projects; endpoints require a project with
/// <c>[Authorize(Policy = "Project:QC")]</c> (see <see cref="ProjectAccess.PolicyFor"/>).
/// </summary>
public sealed class ProjectAccessOptions
{
    public const string SectionName = "ProjectAccess";

    /// <summary>Project names, e.g. RodMain, QC, LDA. Empty (the default) means no project access control.</summary>
    public string[] Projects { get; set; } = [];

    /// <summary>Returns the configured spelling of <paramref name="name"/> (case-insensitive), or null if it is not a project.</summary>
    public string? Find(string? name) =>
        string.IsNullOrWhiteSpace(name)
            ? null
            : Projects.FirstOrDefault(project => string.Equals(project, name.Trim(), StringComparison.OrdinalIgnoreCase));
}

/// <summary>Names shared by the token, the authorization policies and the API.</summary>
public static class ProjectAccess
{
    /// <summary>Claim type for project membership: one claim per project, stored as an Identity user claim and copied into the JWT.</summary>
    public const string ClaimType = "project";

    public const string PolicyPrefix = "Project:";

    /// <summary>Policy name that requires access to <paramref name="project"/>, e.g. "Project:QC". Administrators pass every project policy.</summary>
    public static string PolicyFor(string project) => PolicyPrefix + project;
}
