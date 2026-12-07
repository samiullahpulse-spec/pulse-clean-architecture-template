using MyProject.Application.Common.Models;

namespace MyProject.Application.Common.Interfaces;

/// <summary>Issues access tokens for authenticated users.</summary>
public interface ITokenService
{
    AccessToken CreateAccessToken(AuthenticatedUser user);
}
