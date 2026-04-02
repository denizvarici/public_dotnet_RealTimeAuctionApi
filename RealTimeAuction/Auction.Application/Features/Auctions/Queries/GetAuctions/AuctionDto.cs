using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Application.Features.Auctions.Queries.GetAuctions
{
    public record AuctionDto(
        Guid Id,
        string ItemName,
        decimal ReservePrice,
        string Seller,
        string Winner,
        decimal SoldAmount,
        string Status,
        DateTime CreatedAt
        );
}
