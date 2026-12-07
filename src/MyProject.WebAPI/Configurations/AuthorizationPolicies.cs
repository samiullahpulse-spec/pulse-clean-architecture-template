namespace MyProject.WebAPI.Configurations;

/// <summary>Named authorization policies used with <c>[Authorize(Policy = ...)]</c>.</summary>
public static class AuthorizationPolicies
{
    public const string AdministratorOnly = nameof(AdministratorOnly);
}
