using Auction.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Application.Features.Auctions.Queries.GetAuctions
{
    public class GetAuctionsQueryHandler : IRequestHandler<GetAuctionsQuery, IEnumerable<AuctionDto>>
    {
        private readonly IAuctionRepository _repository;

        public GetAuctionsQueryHandler(IAuctionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<AuctionDto>> Handle(GetAuctionsQuery request, CancellationToken cancellationToken)
        {
            var auctions = await _repository.GetAuctionsAsync();

            var dtoList = auctions.Select(a => new AuctionDto
            (
                a.Id,
                a.ItemName,
                a.ReservePrice,
                a.Seller,
                a.Winner ?? "none",
                a.SoldAmount ?? 0,
                a.Status.ToString(),
                a.CreatedAt
            ));

            return dtoList;
        }
    }
}
