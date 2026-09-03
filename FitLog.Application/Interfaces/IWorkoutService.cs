using FitLog.Application.DTOs.Workout;
using FitLog.Domain.Entities;
using FitLog.Domain.Enums;


namespace FitLog.Application.Interfaces
{
    public interface IWorkoutService
    {
        Task<WorkoutResponseDto> CreateAsync(string userId, CreateWorkoutDto dto);
        Task<WorkoutResponseDto> GetByIdAsync(string workoutId, string currentUserId);
        Task DeleteAsync(string workoutId, string userId);
        Task<IEnumerable<WorkoutResponseDto>> GetByTagAsync(string tagName, string? requestingUserId);
        Task<IEnumerable<WorkoutResponseDto>> GetByUserIdAsync(string userId);
        Task<IEnumerable<WorkoutResponseDto>> GetByTypeAsync(WorkoutType type, string? requestingUserId);
        Task<WorkoutResponseDto> UpdateAsync(string workoutId, string userId, UpdateWorkoutDto dto);
        Task<IEnumerable<WorkoutResponseDto>> GetFeedAsync(string userId, int page, int pageSize, string sortBy = "chronological");

        Task<IEnumerable<WorkoutResponseDto>> GetByUserIdPublicAsync(string userId, string? requestingUserId);
    }
}
