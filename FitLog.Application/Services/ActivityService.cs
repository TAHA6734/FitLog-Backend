using AutoMapper;
using FitLog.Application.DTOs.Workout;
using FitLog.Application.Interfaces;
using FitLog.Domain.Interfaces;
using FitLog.Domain.Entities;

namespace FitLog.Application.Services;

public class ActivityService : IActivityService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IBlockService _blockService;

    public ActivityService(IUnitOfWork unitOfWork, IMapper mapper,IBlockService blockService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _blockService = blockService;
    }

    public async Task<IEnumerable<WorkoutResponseDto>> GetLikedWorkoutsAsync(string userId)
    {
        var allLikes = await _unitOfWork.Likes.GetAllAsync();
        var myLikedWorkoutIds = allLikes
        .Where(l => l.UserId == userId)
        .OrderByDescending(l => l.CreatedAt)
        .Select(l => l.WorkoutId)
        .Distinct()
        .ToList();

        var mySavedIds = await GetMySavedIdsAsync(userId);

        var results = new List<WorkoutResponseDto>();
        foreach (var workoutId in myLikedWorkoutIds)
        {
            var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(workoutId);
            if (workout == null)
                continue;

            var dto = _mapper.Map<WorkoutResponseDto>(workout);
            dto.IsLikedByCurrentUser = true;
            dto.IsSavedByCurrentUser = mySavedIds.Contains(workout.Id);
            results.Add(dto);
        }

        return results;
    }

    public async Task<IEnumerable<WorkoutResponseDto>> GetCommentedWorkoutsAsync(string userId)
    {
        var allComments = await _unitOfWork.Comments.GetAllAsync();
        var myCommentedWorkoutIds = allComments
        .Where(c => c.UserId == userId)
        .GroupBy(c => c.WorkoutId)
        .Select(g => new { WorkoutId = g.Key, LastCommentAt = g.Max(c => c.CreatedAt) })
        .OrderByDescending(g => g.LastCommentAt)
        .Select(g => g.WorkoutId)
        .ToList();

        var mySavedIds = await GetMySavedIdsAsync(userId);

        var results = new List<WorkoutResponseDto>();
        foreach (var workoutId in myCommentedWorkoutIds)
        {
            var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(workoutId);
            if (workout == null)
                continue;

            var dto = _mapper.Map<WorkoutResponseDto>(workout);
            dto.IsLikedByCurrentUser = await _unitOfWork.Likes.HasLikedAsync(userId, workout.Id);
            dto.IsSavedByCurrentUser = mySavedIds.Contains(workout.Id);
            results.Add(dto);
        }

        return results;
    }
    public async Task<IEnumerable<WorkoutResponseDto>> GetCommentedWorkoutsForProfileAsync(string targetUserId, string requestingUserId)
    {
        var allComments = await _unitOfWork.Comments.GetAllAsync();
        var commentedWorkoutIds = allComments
        .Where(c => c.UserId == targetUserId)
        .GroupBy(c => c.WorkoutId)
        .Select(g => new { WorkoutId = g.Key, LastCommentAt = g.Max(c => c.CreatedAt) })
        .OrderByDescending(g => g.LastCommentAt)
        .Select(g => g.WorkoutId)
        .ToList();

        var allFollows = await _unitOfWork.Follows.GetAllAsync();
        var mySavedIds = await GetMySavedIdsAsync(requestingUserId);

        var results = new List<WorkoutResponseDto>();
        foreach (var workoutId in commentedWorkoutIds)
        {
            var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(workoutId);
            if (workout == null)
                continue;

            if (!await CanViewWorkoutForProfileAsync(workout, requestingUserId, allFollows))
                continue;

            var dto = _mapper.Map<WorkoutResponseDto>(workout);
            dto.IsLikedByCurrentUser = await _unitOfWork.Likes.HasLikedAsync(requestingUserId, workout.Id);
            dto.IsSavedByCurrentUser = mySavedIds.Contains(workout.Id);
            results.Add(dto);
        }

        return results;
    }

    private async Task<bool> CanViewWorkoutForProfileAsync(Workout workout, string requestingUserId, IEnumerable<Follow> allFollows)
    {
        if (workout.UserId == requestingUserId)
            return true;

        var isBlocked = await _blockService.IsBlockedAsync(requestingUserId, workout.UserId);
        if (isBlocked)
            return false;

        if (workout.User != null && workout.User.IsPrivate)
        {
            var isAcceptedFollower = allFollows.Any(f =>
            f.FollowerId == requestingUserId && f.FollowingId == workout.UserId && f.IsAccepted);

            if (!isAcceptedFollower)
                return false;
        }

        return true;
    }


    private async Task<HashSet<string>> GetMySavedIdsAsync(string userId)
    {
        var allSaved = await _unitOfWork.SavedWorkouts.GetAllAsync();
        return allSaved.Where(s => s.UserId == userId).Select(s => s.WorkoutId).ToHashSet();
    }
}






