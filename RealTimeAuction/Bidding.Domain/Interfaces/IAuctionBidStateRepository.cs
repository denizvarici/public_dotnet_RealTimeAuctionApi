using Bidding.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Domain.Interfaces
{
    public interface IAuctionBidStateRepository
    {
        Task<AuctionBidState?> GetHighestBidAsync(string auctionId);
        Task UpdateHighestBidAsync(AuctionBidState auctionBidState);
    }
}
