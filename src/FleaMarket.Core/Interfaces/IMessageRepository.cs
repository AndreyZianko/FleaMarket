using FleaMarket.Core.Entities;

namespace FleaMarket.Core.Interfaces;

public interface IMessageRepository
{
    Task<IReadOnlyList<Message>> GetConversationAsync(Guid userId1, Guid userId2, int page, int pageSize);
    Task<IReadOnlyList<Message>> GetUserMessagesAsync(Guid userId, int page, int pageSize);
    Task<Message> AddAsync(Message message);
    Task MarkAsReadAsync(Guid messageId);
}
