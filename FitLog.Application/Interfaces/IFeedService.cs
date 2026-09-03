using FitLog.Application.DTOs.Feed;

namespace FitLog.Application.Interfaces;
public interface IFeedService
{
    Task<IEnumerable<FeedItemDto>> GetFeedAsync(string userId, int page, int pageSize, string sortBy);
    Task<IEnumerable<FeedItemDto>> GetUserTimelineAsync(string targetUserId, string? requestingUserId);
}
