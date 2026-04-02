using Auction.API.Protos;
using Auction.Domain.Interfaces;
using Grpc.Core;
using System;
using System.Threading.Tasks;

namespace Auction.API.GrpcServices;

public class AuctionGrpcService : AuctionGrpc.AuctionGrpcBase
{
    private readonly IAuctionRepository _auctionRepository;

    public AuctionGrpcService(IAuctionRepository auctionRepository)
    {
        _auctionRepository = auctionRepository;
    }

    public override async Task<CheckAuctionResponse> CheckAuctionExists(CheckAuctionRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.AuctionId, out Guid auctionGuid))
        {
            return new CheckAuctionResponse { Exists = false, ReservePrice = 0 };
        }

        var auction = await _auctionRepository.GetAuctionByIdAsync(auctionGuid);

        // 1. İhale veritabanında hiç yoksa
        if (auction == null)
        {
            return new CheckAuctionResponse { Exists = false, ReservePrice = 0 };
        }

        // 2. MİMARIN DOKUNUŞU: İhale var ama aktif değil mi? Veya süresi mi dolmuş?
        if (auction.Status != Domain.Enums.Status.Active || auction.AuctionEnd <= DateTime.UtcNow)
        {
            // İhale fiziksel olarak var olsa da "Teklif Almaya Kapalı" olduğu için 
            // Bidding servisine "Yok/Uygun Değil" diyoruz.
            return new CheckAuctionResponse { Exists = false, ReservePrice = 0 };
        }

        // Sadece ihale aktifse ve süresi geçmemişse onay veriyoruz!
        return new CheckAuctionResponse
        {
            Exists = true,
            ReservePrice = (double)auction.ReservePrice
        };
    }
}