
using FitLog.Domain.Entities;

namespace FitLog.Domain.Interfaces;

public interface IEventRepository : IGenericRepository<Event>
{
    Task<Event?> GetWithParticipantsAsync(string eventId);
    Task<IEnumerable<Event>> GetByGroupIdAsync(string groupId);
}
