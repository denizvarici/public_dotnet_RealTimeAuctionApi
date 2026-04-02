using Bidding.API.Protos;
using Bidding.API.Services;
using Bidding.Application;
using Bidding.Application.Interfaces;
using Bidding.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// İŞTE EKSİK OLAN SİHİRLİ SATIR (gRPC altyapısını sisteme kurar)
builder.Services.AddGrpc();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();

builder.Services.AddGrpcClient<AuctionGrpc.AuctionGrpcClient>(options =>
{
    options.Address = new Uri("https://localhost:7163");
});
builder.Services.AddScoped<IAuctionGrpcService, Bidding.API.Services.AuctionGrpcService>();

builder.Services.AddGrpcClient<AccountGrpc.AccountGrpcClient>(options =>
{
    options.Address = new Uri("https://localhost:7198");
});
builder.Services.AddScoped<IAccountGrpcService, AccountGrpcService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Artık sistem gRPC'yi tanıdığı için bu satır hata vermeyecek!
app.MapGrpcService<BiddingGrpcService>();

app.Run();