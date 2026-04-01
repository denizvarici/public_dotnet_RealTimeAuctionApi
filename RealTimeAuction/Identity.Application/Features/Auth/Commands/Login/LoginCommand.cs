using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Identity.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(
        string Email,
        string Password
        ) : IRequest<string>;
}
