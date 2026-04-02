using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Domain.Entities
{
    public class Bid
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string AuctionId { get; set; }
        public string Bidder { get; set; }
        public decimal Amount { get; set; }
        public DateTime BidTime { get; set; } = DateTime.UtcNow;

    }
}
