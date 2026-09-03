using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitLog.Infrastructure.Persistence.Repositories;

public class MessageRepository : GenericRepository<Message>, IMessageRepository
{
    public MessageRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Message>> GetByConversationIdAsync(string conversationId, int page, int pageSize)
    {
        return await _dbSet
        .Where(m => m.ConversationId == conversationId)
        .Include(m => m.Sender)
        .OrderByDescending(m => m.CreatedAt)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(string conversationId, string userId)
    {
        return await _dbSet.CountAsync(m =>
        m.ConversationId == conversationId &&
        m.SenderId != userId &&
        !m.IsRead);
    }

    public async Task MarkAsReadAsync(string conversationId, string userId)
    {
        var unreadMessages = await _dbSet
        .Where(m => m.ConversationId == conversationId && m.SenderId != userId && !m.IsRead)
        .ToListAsync();

        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
        }
    }
}
