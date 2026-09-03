using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class LikeService : ILikeService
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly IBlockService _blockService;

    public LikeService(IUnitOfWork unitOfWork, INotificationService notificationService, IBlockService blockService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _blockService = blockService;
    }


    public async Task LikeWorkoutAsync(string userId, string workoutId)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        var isBlocked = await _blockService.IsBlockedAsync(userId, workout.UserId);
        if (isBlocked)
            throw new UnauthorizedActionException("Bu antrenmanla etkileşime giremezsiniz.");

        var alreadyLiked = await _unitOfWork.Likes.HasLikedAsync(userId, workoutId);




        if (alreadyLiked)
        {
            throw new ValidationException("Bu antrenmanı zaten beğendiniz ");
        }

        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        var like = new Like
        {
            UserId = userId,
            WorkoutId = workoutId
        };

        await _unitOfWork.Likes.AddAsync(like);
        await _unitOfWork.SaveChangesAsync();

        if(workout.UserId != userId)
        {
            await _notificationService.NotifyLikeAsync(workout.UserId, user.Username, userId,workoutId);
        }
        
        
    }

    public async Task UnlikeWorkoutAsync(string userId, string workoutId)
    {
        var likes = await _unitOfWork.Likes.GetAllAsync();
        var like = likes.FirstOrDefault(l=>l.UserId == userId && l.WorkoutId == workoutId);

        if (like == null)
            throw new NotFoundException("Beğeni bulunamadı.");

        _unitOfWork.Likes.Delete(like);
        await _unitOfWork.SaveChangesAsync();
    }
}
