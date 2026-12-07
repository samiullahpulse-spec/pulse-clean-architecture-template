using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.DTOs.Auth;

namespace MyProject.Application.Features.Auth.Commands.Register;

/// <summary>
/// Registers a user in the "User" role. Transactional because creating the user and
/// assigning the role are two separate saves that must succeed together.
/// </summary>
public sealed record RegisterCommand(string Email, string Password, string? FullName)
    : IRequest<RegisterResponse>, ITransactionalRequest;
