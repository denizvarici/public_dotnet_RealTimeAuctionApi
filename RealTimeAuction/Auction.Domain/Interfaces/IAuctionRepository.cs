using Auction.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Domain.Interfaces
{
    public interface IAuctionRepository
    {
        Task<IEnumerable<Entities.Auction>> GetAuctionsAsync();
        Task<Entities.Auction> GetAuctionByIdAsync(Guid id);
        void AddAuction(Entities.Auction auction);
        void UpdateAuction(Entities.Auction auction);
        void DeleteAuction(Entities.Auction auction);
        Task<bool> SaveChangesAsync();
    }
}
