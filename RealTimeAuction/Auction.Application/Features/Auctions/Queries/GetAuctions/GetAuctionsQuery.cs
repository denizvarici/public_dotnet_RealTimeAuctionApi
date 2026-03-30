using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Application.Features.Auctions.Queries.GetAuctions
{
    public record GetAuctionsQuery : IRequest<IEnumerable<AuctionDto>>;
    
}
