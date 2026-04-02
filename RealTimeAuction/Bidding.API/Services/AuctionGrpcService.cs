using Bidding.API.Protos;
using Bidding.Application;

namespace Bidding.API.Services
{
    public class AuctionGrpcService : IAuctionGrpcService
    {
        private readonly AuctionGrpc.AuctionGrpcClient _grpcClient;

        public AuctionGrpcService(AuctionGrpc.AuctionGrpcClient grpcClient)
        {
            _grpcClient = grpcClient;
        }

        public async Task<bool> CheckAuctionExistsAsync(string auctionId)
        {
            var grpcRequest = new CheckAuctionRequest { AuctionId = auctionId };
            var grpcResponse = await _grpcClient.CheckAuctionExistsAsync(grpcRequest);

            return grpcResponse.Exists;
        }
    }
}
