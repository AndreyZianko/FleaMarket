namespace FleaMarket.Core.Entities;

public class Listing
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "RUB";
    public ListingStatus Status { get; set; } = ListingStatus.Active;
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Guid SellerId { get; set; }
    public User Seller { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<ListingImage> Images { get; set; } = new List<ListingImage>();
}

public enum ListingStatus
{
    Active,
    Sold,
    Reserved,
    Archived
}
