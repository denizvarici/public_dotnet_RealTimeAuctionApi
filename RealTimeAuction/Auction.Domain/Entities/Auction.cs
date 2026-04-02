using Auction.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Domain.Entities
{
    public class Auction
    {
        public Guid Id { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public decimal ReservePrice { get; set; }
        public decimal? SoldAmount { get; set; }
        public string Seller { get; set; }
        public string? Winner { get; set; }
        public DateTime AuctionEnd { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    }
}
