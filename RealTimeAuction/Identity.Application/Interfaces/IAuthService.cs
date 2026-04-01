using Identity.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Identity.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Result, string Message)> RegisterAsync(AppUser user,string password, string role);
        Task<string> LoginAsync(string email, string password);
    }
}
