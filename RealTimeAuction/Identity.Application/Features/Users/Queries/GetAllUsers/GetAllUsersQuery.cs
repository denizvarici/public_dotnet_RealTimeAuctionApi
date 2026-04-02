using Identity.Application.DTOs;
using MediatR;

namespace Identity.Application.Features.Users.Queries.GetAllUsers;

public record GetAllUsersQuery() : IRequest<List<UserDto>>;