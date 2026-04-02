using Bidding.Application.Interfaces; // IAccountGrpcService için eklendi
using Bidding.Domain.Entities;
using Bidding.Domain.Interfaces;
using EventBus.Messages.Events;
using MassTransit;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Bidding.Application.Features.Bids.Commands.PlaceBid
{
    public class PlaceBidCommandHandler : IRequestHandler<PlaceBidCommand, bool>
    {
        private readonly IBidRepository _mongoRepository;
        private readonly IAuctionBidStateRepository _redisRepository;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IAuctionGrpcService _auctionGrpcService;

        // YENİ: Bakiye yönetimi servisi
        private readonly IAccountGrpcService _accountGrpcService;

        public PlaceBidCommandHandler(
            IBidRepository mongoRepository,
            IAuctionBidStateRepository redisRepository,
            IPublishEndpoint publishEndpoint,
            IAuctionGrpcService auctionGrpcService,
            IAccountGrpcService accountGrpcService) // Constructor'a eklendi
        {
            _mongoRepository = mongoRepository;
            _redisRepository = redisRepository;
            _publishEndpoint = publishEndpoint;
            _auctionGrpcService = auctionGrpcService;
            _accountGrpcService = accountGrpcService; // Eşleştirildi
        }

        public async Task<bool> Handle(PlaceBidCommand request, CancellationToken cancellationToken)
        {
            // 1. İhale var mı kontrolü (Auction gRPC)
            var auctionExists = await _auctionGrpcService.CheckAuctionExistsAsync(request.AuctionId);
            if (!auctionExists)
            {
                return false;
            }

            // 2. Mevcut durumu al (Redis)
            var currentState = await _redisRepository.GetHighestBidAsync(request.AuctionId);

            // 3. Teklif kuralı: Mevcut tekliften yüksek olmalı
            if (currentState != null && request.Amount <= currentState.HighestBid)
            {
                return false;
            }

            // 4. KRİTİK: Yeni teklif verenden parayı düş (Identity gRPC)
            // Not: request.Bidder'ın kullanıcının ID'si (Guid string) olduğu varsayılmıştır.
            var deductResult = await _accountGrpcService.UpdateBalanceAsync(request.Bidder, request.Amount, false);
            if (!deductResult.Success)
            {
                // Parası yetmiyorsa (veya kullanıcı yoksa) işlemi iptal et
                return false;
            }

            // 5. KRİTİK: Eski teklif sahibine parasını iade et (Refund)
            // Eğer içeride daha önce teklif vermiş biri varsa, parası boşa çıkarılır.
            if (currentState != null && !string.IsNullOrEmpty(currentState.HighestBidder))
            {
                await _accountGrpcService.UpdateBalanceAsync(currentState.HighestBidder, currentState.HighestBid, true);
            }

            // 6. Yeni durumu Redis'e kaydet
            var newState = new AuctionBidState
            {
                AuctionId = request.AuctionId,
                HighestBid = request.Amount,
                HighestBidder = request.Bidder
            };
            await _redisRepository.UpdateHighestBidAsync(newState);

            // 7. MongoDb'ye kalıcı olarak kaydet
            var bid = new Bid
            {
                AuctionId = request.AuctionId,
                Bidder = request.Bidder,
                Amount = request.Amount
            };
            await _mongoRepository.AddBidAsync(bid);

            // 8. RabbitMQ üzerinden asenkron event fırlat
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