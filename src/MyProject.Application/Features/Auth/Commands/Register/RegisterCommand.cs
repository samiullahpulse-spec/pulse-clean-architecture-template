using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.DTOs.Auth;

namespace MyProject.Application.Features.Auth.Commands.Register;

/// <summary>
/// Registers a user in the "User" role, plus the role of the chosen <paramref name="UserType"/> when
/// user types are configured (<c>Registration:UserTypes</c>). Transactional because creating the user
/// and assigning roles are separate saves that must succeed together.
/// </summary>
public sealed record RegisterCommand(string Email, string Password, string? FullName, string? UserType = null)
    : IRequest<RegisterResponse>, ITransactionalRequest;
