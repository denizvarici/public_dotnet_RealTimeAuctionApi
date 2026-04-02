namespace Bidding.Application.Interfaces;

public interface IAccountGrpcService
{
    Task<(bool Success, string Message)> UpdateBalanceAsync(string userId, decimal amount, bool isRefund);
}