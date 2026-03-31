using Bidding.Domain.Entities;
using Bidding.Domain.Interfaces;
using EventBus.Messages.Events;
using MassTransit;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bidding.Application.Features.Bids.Commands.PlaceBid
{
    public class PlaceBidCommandHandler : IRequestHandler<PlaceBidCommand, bool>
    {
        private readonly IBidRepository _mongoRepository;
        private readonly IAuctionBidStateRepository _redisRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public PlaceBidCommandHandler(IBidRepository mongoRepository, IAuctionBidStateRepository redisRepository, IPublishEndpoint publishEndpoint)
        {
            _mongoRepository = mongoRepository;
            _redisRepository = redisRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<bool> Handle(PlaceBidCommand request, CancellationToken cancellationToken)
        {
            var currentState = await _redisRepository.GetHighestBidAsync(request.AuctionId);

            //business rules
            if (currentState != null && request.Amount <= currentState.HighestBid)
            {
                return false;
            }

            var newState = new AuctionBidState
            {
                AuctionId = request.AuctionId,
                HighestBid = request.Amount,
                HighestBidder = request.Bidder
            };

            await _redisRepository.UpdateHighestBidAsync(newState);

            var bid = new Bid
            {
                AuctionId = request.AuctionId,
                Bidder = request.Bidder,
                Amount = request.Amount
            };

            await _mongoRepository.AddBidAsync(bid);

            var eventMessage = new BidPlacedEvent(
                    bid.AuctionId,
                    bid.Bidder,
                    bid.Amount,
                    bid.BidTime
                );

            await _publishEndpoint.Publish(eventMessage, cancellationToken);

            return true;
        }
    }
}
