using MediatR;
using MyProject.Application.DTOs.Auth;

namespace MyProject.Application.Features.Auth.Commands.Login;

/// <summary>Exchanges credentials for a JWT access token.</summary>
public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
