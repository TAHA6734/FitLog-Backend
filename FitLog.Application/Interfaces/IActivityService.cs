using FitLog.Application.DTOs.Workout;

namespace FitLog.Application.Interfaces;

public interface IActivityService
{
    Task<IEnumerable<WorkoutResponseDto>> GetLikedWorkoutsAsync(string userId);
    Task<IEnumerable<WorkoutResponseDto>> GetCommentedWorkoutsAsync(string userId);
    Task<IEnumerable<WorkoutResponseDto>> GetCommentedWorkoutsForProfileAsync(string targetUserId, string requestingUserId);
}
