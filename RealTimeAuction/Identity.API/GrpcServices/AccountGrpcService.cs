using Grpc.Core;
using Identity.API.Protos;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.GrpcServices;

public class AccountGrpcService : AccountGrpc.AccountGrpcBase
{
    private readonly UserManager<AppUser> _userManager;

    public AccountGrpcService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public override async Task<AccountResponse> UpdateBalance(UpdateBalanceRequest request, ServerCallContext context)
    {
        var user = await _userManager.FindByIdAsync(request.UserId)
               ?? await _userManager.FindByEmailAsync(request.UserId);
        if (user == null) return new AccountResponse { Success = false, Message = "Kullanıcı bulunamadı." };

        if (request.IsRefund)
        {
            user.Balance += (decimal)request.Amount;
        }
        else
        {
            if (user.Balance < (decimal)request.Amount)
                return new AccountResponse { Success = false, Message = "Yetersiz bakiye!" };

            user.Balance -= (decimal)request.Amount;
        }

        var result = await _userManager.UpdateAsync(user);

        return new AccountResponse
        {
            Success = result.Succeeded,
            NewBalance = (double)user.Balance,
            Message = result.Succeeded ? "Bakiye güncellendi" : "Güncelleme hatası"
        };
    }
}