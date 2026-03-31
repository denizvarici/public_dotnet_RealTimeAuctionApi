using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Application.Features.Bids.Commands.PlaceBid
{
    public record PlaceBidCommand(
            string AuctionId,
            string Bidder,
            decimal Amount
        ) : IRequest<bool>;
   
}
