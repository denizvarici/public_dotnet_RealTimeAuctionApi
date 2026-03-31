using Bidding.Domain.Entities;
using Bidding.Domain.Interfaces;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Infrastructure.Repositories
{
    public class BidRepository : IBidRepository
    {
        private readonly IMongoCollection<Bid> _bids;

        public BidRepository(IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase("BiddingDb");
            _bids = database.GetCollection<Bid>("Bids");
        }

        public Task AddBidAsync(Bid bid) => _bids.InsertOneAsync(bid);

        public async Task<IEnumerable<Bid>> GetBidsByAuctionId(string auctionId)
        => await _bids.Find(b => b.AuctionId.Equals(auctionId)).ToListAsync();
    }
}
