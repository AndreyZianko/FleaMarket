namespace FleaMarket.Api.Models;

public record SendMessageRequest(Guid ReceiverId, string Text, Guid? ListingId);
