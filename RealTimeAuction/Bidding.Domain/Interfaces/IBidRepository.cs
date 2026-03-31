using Bidding.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Domain.Interfaces
{
    public interface IBidRepository
    {
        Task AddBidAsync(Bid bid);
        Task<IEnumerable<Bid>> GetBidsByAuctionId(string auctionId);
    }
}
