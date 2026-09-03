using FitLog.Application.DTOs.Workout;
using FitLog.Application.DTOs.Repost;

namespace FitLog.Application.DTOs.Feed;

public class FeedItemDto
{
    public string Type { get; set; } = string.Empty;
    public DateTime SortDate { get; set; }
    public WorkoutResponseDto? Workout { get; set; }
    public RepostResponseDto? Repost { get; set; }
}
