using Bidding.API.Protos;
using Bidding.Domain.Interfaces;
using Grpc.Core;

namespace Bidding.API.Services;

public class BiddingGrpcService : BiddingGrpc.BiddingGrpcBase
{
    private readonly IAuctionBidStateRepository _redisRepository;

    public BiddingGrpcService(IAuctionBidStateRepository redisRepository)
    {
        _redisRepository = redisRepository;
    }

    public override async Task<GetHighestBidResponse> GetHighestBid(GetHighestBidRequest request, ServerCallContext context)
    {
        var currentState = await _redisRepository.GetHighestBidAsync(request.AuctionId);

        if (currentState == null)
        {
            return new GetHighestBidResponse { HasBids = false };
        }

        return new GetHighestBidResponse
        {
            HasBids = true,
            HighestBidder = currentState.HighestBidder,
            Amount = (double)currentState.HighestBid
        };
    }
}