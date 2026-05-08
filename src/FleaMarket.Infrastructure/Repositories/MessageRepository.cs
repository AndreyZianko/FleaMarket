using FleaMarket.Core.Entities;
using FleaMarket.Core.Interfaces;
using FleaMarket.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FleaMarket.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly FleaMarketDbContext _db;

    public MessageRepository(FleaMarketDbContext db) => _db = db;

    public async Task<IReadOnlyList<Message>> GetConversationAsync(Guid userId1, Guid userId2, int page, int pageSize) =>
        await _db.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Where(m => (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                        (m.SenderId == userId2 && m.ReceiverId == userId1))
            .OrderByDescending(m => m.SentAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<IReadOnlyList<Message>> GetUserMessagesAsync(Guid userId, int page, int pageSize) =>
        await _db.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .OrderByDescending(m => m.SentAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<Message> AddAsync(Message message)
    {
        _db.Messages.Add(message);
        await _db.SaveChangesAsync();
        return message;
    }

    public async Task MarkAsReadAsync(Guid messageId)
    {
        var message = await _db.Messages.FindAsync(messageId);
        if (message != null)
        {
            message.IsRead = true;
            await _db.SaveChangesAsync();
        }
    }
}
