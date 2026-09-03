
using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitLog.Infrastructure.Persistence.Repositories;

public class EventRepository : GenericRepository<Event>, IEventRepository
{
    public EventRepository(AppDbContext context) : base(context) { }

    public async Task<Event?> GetWithParticipantsAsync(string eventId)
    {
        return await _dbSet
        .Include(e => e.Participants)
        .ThenInclude(p => p.User)
        .Include(e => e.CreatedBy)
        .Include(e => e.Group)
        .FirstOrDefaultAsync(e => e.Id == eventId);
    }

    public async Task<IEnumerable<Event>> GetByGroupIdAsync(string groupId)
    {
        return await _dbSet
        .Where(e => e.GroupId == groupId)
        .Include(e => e.CreatedBy)
        .Include(e => e.Participants)
        .OrderByDescending(e => e.EventDate)
        .ToListAsync();
    }
}
