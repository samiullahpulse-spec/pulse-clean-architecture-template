using Microsoft.AspNetCore.Identity;

namespace MyProject.Infrastructure.Identity;

/// <summary>Application user. Add profile fields here; they become AspNetUsers columns.</summary>
public sealed class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
