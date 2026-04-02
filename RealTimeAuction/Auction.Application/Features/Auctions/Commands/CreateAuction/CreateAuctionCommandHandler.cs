using Auction.Domain.Entities;
using Auction.Domain.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Auction.Application.Features.Auctions.Commands.CreateAuction
{
    public class CreateAuctionCommandHandler : IRequestHandler<CreateAuctionCommand, Guid>
    {
        private readonly IAuctionRepository _repository;

        public CreateAuctionCommandHandler(IAuctionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateAuctionCommand request, CancellationToken cancellationToken)
        {
            var auction = new Domain.Entities.Auction()
            {
                Id = Guid.NewGuid(),
                ItemName = request.ItemName,
                Description = request.Description,
                ReservePrice = request.ReservePrice,
                Seller = request.Seller,
                Status = Domain.Enums.Status.Active, 

                CreatedAt = DateTime.UtcNow,

                AuctionEnd = request.AuctionEnd.ToUniversalTime()
            };

            _repository.AddAuction(auction);

            await _repository.SaveChangesAsync();

            return auction.Id;
        }
    }
}