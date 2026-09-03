using FitLog.Application.DTOs.Workout;

namespace FitLog.Application.Interfaces;

public interface ISavedWorkoutService
{
    Task SaveAsync(string userId,string workoutId);
    Task UnsaveAsync(string userId,string workoutId);
    Task<bool>IsSavedAsync(string userId,string workoutId);
    Task<IEnumerable<WorkoutResponseDto>> GetSavedWorkoutsAsync(string userId);

}
