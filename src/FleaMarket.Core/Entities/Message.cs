namespace FleaMarket.Core.Entities;

public class Message
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public Guid SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public Guid ReceiverId { get; set; }
    public User Receiver { get; set; } = null!;

    public Guid? ListingId { get; set; }
    public Listing? Listing { get; set; }
}
