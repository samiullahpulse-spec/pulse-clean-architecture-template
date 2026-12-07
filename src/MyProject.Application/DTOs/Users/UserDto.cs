namespace MyProject.Application.DTOs.Users;

/// <summary>A user as shown to administrators.</summary>
public sealed record UserDto(
    string Id,
    string Email,
    string? FullName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Projects);
