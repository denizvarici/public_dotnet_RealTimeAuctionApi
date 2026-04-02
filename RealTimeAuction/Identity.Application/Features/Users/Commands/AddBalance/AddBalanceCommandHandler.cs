using Identity.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.Application.Features.Users.Commands.AddBalance;

public class AddBalanceCommandHandler : IRequestHandler<AddBalanceCommand, (bool Success, string Message, decimal NewBalance)>
{
    private readonly UserManager<AppUser> _userManager;

    public AddBalanceCommandHandler(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<(bool Success, string Message, decimal NewBalance)> Handle(AddBalanceCommand request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
            return (false, "Yüklenecek tutar 0'dan büyük olmalıdır.", 0);

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
            return (false, "Kullanıcı bulunamadı.", 0);

        user.Balance += request.Amount;
        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return (false, "Bakiye güncellenirken bir hata oluştu.", user.Balance);

        return (true, "Bakiye başarıyla yüklendi.", user.Balance);
    }
}