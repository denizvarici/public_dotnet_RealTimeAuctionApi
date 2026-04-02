using Identity.Application.DTOs;
using Identity.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly UserManager<AppUser> _userManager;

    public GetAllUsersQueryHandler(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = _userManager.Users.ToList();
        // AppUser'ı tertemiz UserDto'ya çeviriyoruz
        return users.Select(u => new UserDto(
            u.Id,
            u.Email!,
            u.FirstName,
            u.LastName,
            u.Balance
        )).ToList();
    }
}