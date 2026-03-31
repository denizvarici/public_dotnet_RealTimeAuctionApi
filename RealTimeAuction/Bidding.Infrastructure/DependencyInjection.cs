using Bidding.Domain.Interfaces;
using Bidding.Infrastructure.Repositories;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using StackExchange.Redis;
namespace Bidding.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            //redis  
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var redisConnection = configuration.GetConnectionString("Redis");
                return ConnectionMultiplexer.Connect(redisConnection!);
            });
            //mongo db
            services.AddSingleton<IMongoClient>(sp =>
            {
                var mongoConnection = configuration.GetConnectionString("MongoDb");
                return new MongoClient(mongoConnection);
            });

            services.AddScoped<IBidRepository, BidRepository>();
            services.AddScoped<IAuctionBidStateRepository, AuctionBidStateRepository>();

            services.AddMassTransit(config =>
            {
                config.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host("localhost", "/", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });
                });
            });

            return services;
        }
    }
}
