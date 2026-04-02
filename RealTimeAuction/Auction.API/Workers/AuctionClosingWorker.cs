using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Auction.API.Protos; // gRPC Client için en kritik namespace!
using Auction.Domain.Enums;
using Auction.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Auction.API.Workers
{
    // BackgroundService sınıfından miras alıyoruz. Bu onu arka plan işçisi yapar.
    public class AuctionClosingWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AuctionClosingWorker> _logger;

        public AuctionClosingWorker(IServiceProvider serviceProvider, ILogger<AuctionClosingWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Açık Artırma Kapatma Robotu uyandı ve göreve başladı...");

            // stoppingToken iptal edilene kadar (uygulama kapanana kadar) sonsuz döngüde çalışır
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Singleton içinde Scoped kullanabilmek için yeni bir Scope (Kapsam) yaratıyoruz
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        // Scope içinden DbContext ve gRPC Client'ı çekiyoruz
                        var dbContext = scope.ServiceProvider.GetRequiredService<AuctionDbContext>();
                        var grpcClient = scope.ServiceProvider.GetRequiredService<BiddingGrpc.BiddingGrpcClient>();

                        // İş Kuralı: Bitiş tarihi (AuctionEnd) şu anki zamandan geçmiş olan VE hala aktif olan ihaleleri bul
                        var expiredAuctions = await dbContext.Auctions
                            .Where(a => a.Status == Status.Active && a.AuctionEnd <= DateTime.UtcNow)
                            .ToListAsync(stoppingToken);

                        if (expiredAuctions.Any())
                        {
                            foreach (var auction in expiredAuctions)
                            {
                                _logger.LogInformation($"İhale süresi doldu! Kapatılıyor... ID: {auction.Id}");

                                // Durumunu Finished (Bitti) olarak çek
                                auction.Status = Status.Finished;

                                try
                                {
                                    // 1. Bidding servisine ışık hızıyla sor!
                                    var bidRequest = new GetHighestBidRequest { AuctionId = auction.Id.ToString() };
                                    var bidResponse = await grpcClient.GetHighestBidAsync(bidRequest, cancellationToken: stoppingToken);

                                    // 2. Eğer teklif veren olmuşsa, bilgileri kaydet
                                    if (bidResponse.HasBids)
                                    {
                                        auction.Winner = bidResponse.HighestBidder;
                                        auction.SoldAmount = (decimal)bidResponse.Amount;

                                        _logger.LogInformation($"Kazanan: {auction.Winner}, Fiyat: {auction.SoldAmount}");
                                    }
                                    else
                                    {
                                        _logger.LogInformation($"İhale ID: {auction.Id} için hiç teklif gelmemiş.");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError($"Bidding servisine erişilemedi (gRPC Hatası): {ex.Message}");
                                }
                            }

                            // Tüm değişiklikleri veritabanına tek seferde kaydet
                            await dbContext.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"{expiredAuctions.Count} adet açık artırma başarıyla kapatıldı.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Robot çalışırken bir hata oluştu: {ex.Message}");
                }

                // Robotu 10 saniye uyut. 10 saniye sonra döngü tekrar başa dönecek.
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}