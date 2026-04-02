using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Application.Features.Auctions.Commands.CreateAuction
{
    public record CreateAuctionCommand(
        string ItemName,
        string Description,
        decimal ReservePrice,
        string Seller,
        DateTime AuctionEnd
        ) : IRequest<Guid>;
    
}
