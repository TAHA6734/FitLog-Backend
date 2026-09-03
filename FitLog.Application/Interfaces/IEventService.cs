using FitLog.Application.DTOs.Event;

namespace FitLog.Application.Interfaces;

public interface IEventService
{
    Task<EventResponseDto> CreateAsync(string groupId, string userId, CreateEventDto dto);
    Task<EventResponseDto> GetByIdAsync(string eventId, string requestingUserId);
    Task<IEnumerable<EventResponseDto>> GetByGroupIdAsync(string groupId, string requestingUserId);
    Task RespondAsync(string eventId, string userId, RespondToEventDto dto);
    Task DeleteAsync(string eventId, string userId);
}
