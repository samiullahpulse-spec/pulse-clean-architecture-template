using MediatR;
using MyProject.Application.Common.Interfaces;
using MyProject.Application.DTOs.Users;

namespace MyProject.Application.Features.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler(IIdentityService identityService)
    : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    public Task<IReadOnlyList<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken) =>
        identityService.GetUsersAsync(request.Search, GetUsersQuery.MaxResults, cancellationToken);
}
