using FitLog.Application.DTOs.Repost;

namespace FitLog.Application.Interfaces;

public interface IRepostService
{
    Task<RepostResponseDto> CreateAsync(string userId , string workoutId,CreateRepostDto dto);
    Task DeleteAsync(string repostId,string userId);
Task<IEnumerable<RepostResponseDto>> GetUserRepostsAsync(string userId, string? viewerId = null);
    Task<IEnumerable<RepostResponseDto>> GetFeedRepostsAsync(string userId);
}
