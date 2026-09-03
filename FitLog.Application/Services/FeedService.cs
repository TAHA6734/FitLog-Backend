using FitLog.Application.DTOs.Feed;
using FitLog.Application.Interfaces;

namespace FitLog.Application.Services;

public class FeedService : IFeedService
{
    private readonly IWorkoutService _workoutService;
    private readonly IRepostService _repostService;

    public FeedService(IWorkoutService workoutService, IRepostService repostService)
    {
        _workoutService = workoutService;
        _repostService = repostService;
    }

    public async Task<IEnumerable<FeedItemDto>> GetFeedAsync(string userId, int page, int pageSize, string sortBy)
    {
        var workouts = await _workoutService.GetFeedAsync(userId, page, pageSize, sortBy);
        var reposts = await _repostService.GetFeedRepostsAsync(userId);

        var items = new List<FeedItemDto>();

        foreach (var w in workouts)
            items.Add(new FeedItemDto { Type = "workout", SortDate = w.CreatedAt, Workout = w });

        foreach (var r in reposts)
            items.Add(new FeedItemDto { Type = "repost", SortDate = r.CreatedAt, Repost = r });

        if (sortBy.Equals("engagement", StringComparison.OrdinalIgnoreCase))
        {
            return items
            .OrderByDescending(i => i.Type == "workout"
            ? (i.Workout!.LikeCount + i.Workout!.CommentCount)
            : (i.Repost!.Workout.LikeCount + i.Repost!.Workout.CommentCount))
            .ThenByDescending(i => i.SortDate)
            .Take(pageSize);
        }

        return items.OrderByDescending(i => i.SortDate).Take(pageSize);
    }


    public async Task<IEnumerable<FeedItemDto>> GetUserTimelineAsync(string targetUserId, string? requestingUserId)
    {
        var workouts = await _workoutService.GetByUserIdPublicAsync(targetUserId, requestingUserId);
        var reposts = await _repostService.GetUserRepostsAsync(targetUserId);

        var items = new List<FeedItemDto>();

        foreach (var w in workouts)
            items.Add(new FeedItemDto { Type = "workout", SortDate = w.CreatedAt, Workout = w });

        foreach (var r in reposts)
            items.Add(new FeedItemDto { Type = "repost", SortDate = r.CreatedAt, Repost = r });

        return items.OrderByDescending(i => i.SortDate);
    }
}






