using Auction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Infrastructure.Data
{
    public class AuctionDbContext : DbContext
    {
        public DbSet<Domain.Entities.Auction> Auctions { get; set; }

        public AuctionDbContext(DbContextOptions<AuctionDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
