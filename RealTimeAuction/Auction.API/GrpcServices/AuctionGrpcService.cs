using Auction.API.Protos;
using Auction.Domain.Interfaces;
using Grpc.Core;

namespace Auction.API.GrpcServices;

public class AuctionGrpcService : AuctionGrpc.AuctionGrpcBase
{
    private readonly IAuctionRepository _auctionRepository;

    public AuctionGrpcService(IAuctionRepository auctionRepository)
    {
        _auctionRepository = auctionRepository;
    }

    public override async Task<CheckAuctionResponse> CheckAuctionExists(CheckAuctionRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.AuctionId, out Guid auctionGuid))
        {
            return new CheckAuctionResponse { Exists = false };
        }

        var auction = await _auctionRepository.GetAuctionByIdAsync(auctionGuid);

        return new CheckAuctionResponse
        {
            Exists = auction != null
        };
    }
}