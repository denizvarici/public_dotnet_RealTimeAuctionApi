using Auction.Domain.Interfaces;
using Auction.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Infrastructure.Repositories
{
    public class AuctionRepository : IAuctionRepository
    {
        private readonly AuctionDbContext _context;

        public AuctionRepository(AuctionDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Domain.Entities.Auction>> GetAuctionsAsync()
            => await _context.Auctions.OrderBy(x=>x.ItemName).ToListAsync();
        public async Task<Domain.Entities.Auction> GetAuctionByIdAsync(Guid id)
            => await _context.Auctions.FindAsync(id);
        public void AddAuction(Domain.Entities.Auction auction)
            => _context.Auctions.Add(auction);
        public void UpdateAuction(Domain.Entities.Auction auction)
            => _context.Auctions.Update(auction);
        public void DeleteAuction(Domain.Entities.Auction auction)
            => _context.Auctions.Remove(auction);
        public async Task<bool> SaveChangesAsync()
            => await _context.SaveChangesAsync() > 0;






    }
}
