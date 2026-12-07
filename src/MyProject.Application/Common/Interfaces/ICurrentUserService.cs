namespace MyProject.Application.Common.Interfaces;

/// <summary>Information about the user executing the current request.</summary>
public interface ICurrentUserService
{
    /// <summary>User id (JWT "sub" claim), or null when anonymous.</summary>
    string? UserId { get; }

    string? UserName { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}
