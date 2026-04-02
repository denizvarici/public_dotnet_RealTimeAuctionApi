using Auction.API.GrpcServices;
using Auction.API.Protos;
using Auction.Application;
using Auction.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddGrpc();

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddGrpcClient<BiddingGrpc.BiddingGrpcClient>(options =>
{
    options.Address = new Uri("https://localhost:7075");
});
builder.Services.AddHostedService<Auction.API.Workers.AuctionClosingWorker>();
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
app.MapGrpcService<AuctionGrpcService>();

app.Run();
