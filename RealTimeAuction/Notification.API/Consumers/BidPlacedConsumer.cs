using EventBus.Messages.Events;
using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Notification.API.Hubs;

namespace Notification.API.Consumers
{
    public class BidPlacedConsumer : IConsumer<BidPlacedEvent>
    {
        private readonly IHubContext<AuctionHub> _hubContext;

        public BidPlacedConsumer(IHubContext<AuctionHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Consume(ConsumeContext<BidPlacedEvent> context)
        {
            var message = context.Message;

            await _hubContext.Clients.Group(message.AuctionId).SendAsync("ReceiveNewBid", new
            {
                message.AuctionId,
                message.Bidder,
                message.Amount,
                message.BidTime
            });

            Console.WriteLine($"[SignalR] {message.AuctionId} ID'li ürüne {message.Bidder} tarafından {message.Amount}$ teklif geldi. Kullanıcılara iletildi!");
        }
    }
}
