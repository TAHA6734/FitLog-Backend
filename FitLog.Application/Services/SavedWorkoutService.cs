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
    private readonly IBlockService _blockService;

    public SavedWorkoutService(IUnitOfWork unitOfWork, IMapper mapper, IBlockService blockService)
    {
        _blockService = blockService;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task SaveAsync(string userId, string workoutId)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        await WorkoutAccess.EnsureCanViewAsync(_unitOfWork, _blockService, workout.UserId, userId);

        var alreadySaved = await _unitOfWork.SavedWorkouts.AnyAsync(s => s.UserId == userId && s.WorkoutId == workoutId);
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
        var saved = await _unitOfWork.SavedWorkouts.FirstOrDefaultAsync(s => s.UserId == userId && s.WorkoutId == workoutId);
        if (saved == null)
            throw new NotFoundException("Bu antrenman kayıtlı değil.");

        _unitOfWork.SavedWorkouts.Delete(saved);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsSavedAsync(string userId, string workoutId)
    {
        return await _unitOfWork.SavedWorkouts.AnyAsync(s => s.UserId == userId && s.WorkoutId == workoutId);
    }

    public async Task<IEnumerable<WorkoutResponseDto>> GetSavedWorkoutsAsync(string userId)
    {
        var mySaved = (await _unitOfWork.SavedWorkouts.FindAsync(s => s.UserId == userId))
        .OrderByDescending(s => s.CreatedAt)
        .ToList();

        var results = new List<WorkoutResponseDto>();
        foreach (var saved in mySaved)
        {
            var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(saved.WorkoutId);
            if (workout == null)
                continue;

            // Kaydedildikten sonra hesap gizlendiyse / engelleme olduysa artık gösterme
            if (!await WorkoutAccess.CanViewAsync(_unitOfWork, _blockService, workout.UserId, userId))
                continue;

            var dto = _mapper.Map<WorkoutResponseDto>(workout);
            dto.IsLikedByCurrentUser = await _unitOfWork.Likes.HasLikedAsync(userId, workout.Id);
            results.Add(dto);
        }

        return results;
    }
}
