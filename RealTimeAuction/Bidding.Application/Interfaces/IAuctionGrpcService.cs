namespace Bidding.Application.Interfaces;

public interface IAuctionGrpcService
{
    Task<(bool Exists, decimal ReservePrice)> CheckAuctionDetailsAsync(string auctionId);
}