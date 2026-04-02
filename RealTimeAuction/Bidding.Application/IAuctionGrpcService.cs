using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Application
{
    public interface IAuctionGrpcService
    {
        Task<bool> CheckAuctionExistsAsync(string auctionId);
    }
}
