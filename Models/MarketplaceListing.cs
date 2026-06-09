using System.ComponentModel.DataAnnotations;

namespace HikeD.Models;

public class MarketplaceListing
{
    [Key]
    public int ListingId { get; set; }
    public int UserId { get; set; }
    [Required] public string Title { get; set; }
    [Required] public string Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public string? Condition { get; set; }
    public string? ImagePath { get; set; }
    public string ContactInfo { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
