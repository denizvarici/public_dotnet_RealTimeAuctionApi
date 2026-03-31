using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Domain.Entities
{
    public class AuctionBidState
    {
        public string AuctionId { get; set; }
        public decimal HighestBid { get; set; }
        public string HighestBidder { get; set; }
    }
}
