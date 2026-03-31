using Bidding.Domain.Entities;
using Bidding.Domain.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace Bidding.Infrastructure.Repositories
{
    public class AuctionBidStateRepository : IAuctionBidStateRepository
    {
        private readonly IDatabase _redis;
        public AuctionBidStateRepository(IConnectionMultiplexer muxer)
        {
            _redis = muxer.GetDatabase();
        }
        public async Task<AuctionBidState?> GetHighestBidAsync(string auctionId)
        {
            var data = await _redis.StringGetAsync(auctionId);
            if (data.IsNullOrEmpty) return null;

            return JsonSerializer.Deserialize<AuctionBidState>(data.ToString());

        }

        public async Task UpdateHighestBidAsync(AuctionBidState auctionBidState)
        {
            var data = JsonSerializer.Serialize(auctionBidState);
            await _redis.StringSetAsync(auctionBidState.AuctionId, data);
        }
    }
}
