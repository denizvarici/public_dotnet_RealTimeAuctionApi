using Identity.Application.Interfaces;
using Identity.Domain;
using Identity.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Identity.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, (bool Success, string Message)>
    {
        private readonly IAuthService _authService;

        public RegisterCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<(bool Success, string Message)> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new AppUser()
            {
                UserName = request.Email, //this will work
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Balance = request.InitialBalance
            };

            return await _authService.RegisterAsync(user, request.Password, request.Role);
        }
    }
}
