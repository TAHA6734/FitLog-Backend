using AutoMapper;
using FitLog.Application.DTOs.Workout;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class SavedWorkoutService : ISavedWorkoutService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SavedWorkoutService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task SaveAsync(string userId, string workoutId)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        var allSaved = await _unitOfWork.SavedWorkouts.GetAllAsync();
        var alreadySaved = allSaved.Any(s => s.UserId == userId && s.WorkoutId == workoutId);
        if (alreadySaved)
            throw new ValidationException("Bu antrenman zaten kayıtlı.");

        var saved = new SavedWorkout
        {
            UserId = userId,
            WorkoutId = workoutId
        };

        await _unitOfWork.SavedWorkouts.AddAsync(saved);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UnsaveAsync(string userId, string workoutId)
    {
        var allSaved = await _unitOfWork.SavedWorkouts.GetAllAsync();
        var saved = allSaved.FirstOrDefault(s => s.UserId == userId && s.WorkoutId == workoutId);
        if (saved == null)
            throw new NotFoundException("Bu antrenman kayıtlı değil.");

        _unitOfWork.SavedWorkouts.Delete(saved);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsSavedAsync(string userId, string workoutId)
    {
        var allSaved = await _unitOfWork.SavedWorkouts.GetAllAsync();
        return allSaved.Any(s => s.UserId == userId && s.WorkoutId == workoutId);
    }

    public async Task<IEnumerable<WorkoutResponseDto>> GetSavedWorkoutsAsync(string userId)
    {
        var allSaved = await _unitOfWork.SavedWorkouts.GetAllAsync();
        var mySaved = allSaved
        .Where(s => s.UserId == userId)
        .OrderByDescending(s => s.CreatedAt)
        .ToList();

        var results = new List<WorkoutResponseDto>();
        foreach (var saved in mySaved)
        {
            var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(saved.WorkoutId);
            if (workout == null)
                continue;

            var dto = _mapper.Map<WorkoutResponseDto>(workout);
            dto.IsLikedByCurrentUser = await _unitOfWork.Likes.HasLikedAsync(userId, workout.Id);
            results.Add(dto);
        }

        return results;
    }
}
