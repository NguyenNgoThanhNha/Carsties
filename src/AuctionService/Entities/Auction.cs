using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuctionService.Entities;

[Table("Auctions")]
public class Auction
{
    [Key]
    public Guid Id { get; set; }

    public decimal ReservePrice { get; set; }
    
    public string Seller { get; set; } = string.Empty;
    
    public string Winner { get; set; } = string.Empty;
    
    public decimal? SoldAmount { get; set; }
    
    public decimal? CurrentHighBid { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    
    public DateTime AuctionEnd { get; set; }
    
    public Status Status { get; set; }
    
    public Item Item { get; set; } = new Item();
}