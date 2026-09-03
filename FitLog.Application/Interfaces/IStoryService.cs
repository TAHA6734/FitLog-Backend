using FitLog.Application.DTOs.Story;

namespace FitLog.Application.Interfaces;

public interface IStoryService
{
    Task<StoryResponseDto> CreateAsync(string userId, CreateStoryDto dto);
    Task<IEnumerable<StoryFeedGroupDto>> GetFeedStoriesAsync(string userId);
    Task MarkViewedAsync(string storyId, string viewerId);
    Task<IEnumerable<StoryViewerDto>> GetViewersAsync(string storyId, string ownerId);
    Task DeleteAsync(string storyId, string userId);
}
