using Bidding.API.Protos; 
using Bidding.Application.Interfaces;

namespace Bidding.API.Services
{
    public class AccountGrpcService : IAccountGrpcService
    {
        private readonly AccountGrpc.AccountGrpcClient _grpcClient;

        public AccountGrpcService(AccountGrpc.AccountGrpcClient grpcClient)
        {
            _grpcClient = grpcClient;
        }

        public async Task<(bool Success, string Message)> UpdateBalanceAsync(string userId, decimal amount, bool isRefund)
        {
            var request = new UpdateBalanceRequest
            {
                UserId = userId,
                Amount = (double)amount, // decimal'i double'a cast ediyoruz
                IsRefund = isRefund
            };

            var response = await _grpcClient.UpdateBalanceAsync(request);

            return (response.Success, response.Message);
        }
    }
}