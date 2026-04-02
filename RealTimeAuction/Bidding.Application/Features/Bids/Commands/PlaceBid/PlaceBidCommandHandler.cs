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
            // 1. İhale var mı VE Başlangıç Fiyatı (ReservePrice) nedir?
            var auctionDetails = await _auctionGrpcService.CheckAuctionDetailsAsync(request.AuctionId);
            if (!auctionDetails.Exists)
            {
                return false;
            }

            // 2. Mevcut durumu al (Redis)
            var currentState = await _redisRepository.GetHighestBidAsync(request.AuctionId);

            // 3. TEKLİF KURALLARI (BUSINESS RULES)
            if (currentState == null)
            {
                // İLK TEKLİF: Teklif, satıcının belirlediği başlangıç fiyatından (ReservePrice) küçük olamaz!
                if (request.Amount < auctionDetails.ReservePrice)
                {
                    return false;
                }
            }
            else
            {
                // SONRAKİ TEKLİFLER: Teklif, mevcut en yüksek tekliften (HighestBid) küçük veya eşit olamaz!
                if (request.Amount <= currentState.HighestBid)
                {
                    return false;
                }
            }

            // 4. Yeni teklif verenden parayı düş (Identity gRPC)
            var deductResult = await _accountGrpcService.UpdateBalanceAsync(request.Bidder, request.Amount, false);
            if (!deductResult.Success)
            {
                return false;
            }

            // 5. Eski teklif sahibine parasını iade et (Refund)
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