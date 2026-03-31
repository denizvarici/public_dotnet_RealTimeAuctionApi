using System;
using System.Collections.Generic;
using System.Text;

namespace EventBus.Messages.Events
{
    public record BidPlacedEvent(
            string AuctionId,
            string Bidder,
            decimal Amount,
            DateTime BidTime
        );
    
}
