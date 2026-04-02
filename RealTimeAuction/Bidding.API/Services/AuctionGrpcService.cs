using Bidding.API.Protos;
using Bidding.Application.Interfaces;

namespace Bidding.API.Services
{
    public class AuctionGrpcService : IAuctionGrpcService
    {
        private readonly AuctionGrpc.AuctionGrpcClient _grpcClient;

        public AuctionGrpcService(AuctionGrpc.AuctionGrpcClient grpcClient)
        {
            _grpcClient = grpcClient;
        }

        public async Task<(bool Exists, decimal ReservePrice)> CheckAuctionDetailsAsync(string auctionId)
        {
            var grpcRequest = new CheckAuctionRequest { AuctionId = auctionId };
            var grpcResponse = await _grpcClient.CheckAuctionExistsAsync(grpcRequest);

            return (grpcResponse.Exists, (decimal)grpcResponse.ReservePrice);
        }
    }
}
