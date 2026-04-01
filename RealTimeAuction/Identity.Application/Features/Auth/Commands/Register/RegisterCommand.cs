using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Identity.Application.Features.Auth.Commands.Register
{
    public record RegisterCommand(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string Role,
        decimal InitialBalance = 0

        ) : IRequest<(bool Success, string Message)>;
}
