using FitLog.Domain.Enums;

namespace FitLog.Application.DTOs.Workout
{
    public class WorkoutResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string? UserProfilePhotoUrl { get; set; }
        public bool UserIsPremium { get; set; }

        public WorkoutType Type { get; set; }
        public string? Description { get; set; }
        public string? PhotoUrl { get; set; }
        public string? VideoUrl { get; set; }
        public TimeSpan? Duration { get; set; }
        public double? Distance { get; set; }
        public double? WeightKg { get; set; }
        public int? Reps { get; set; }
        public int? Sets { get; set; }
        public double? DistanceMeters { get; set; }
        public string? FocusArea { get; set; }
        public string? CustomStat {  get; set; }

        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public bool IsSavedByCurrentUser { get; set; }

        public DateTime CreatedAt   { get; set; }
        public List<CoordinateDto>? Route { get; set; }

    }
}
