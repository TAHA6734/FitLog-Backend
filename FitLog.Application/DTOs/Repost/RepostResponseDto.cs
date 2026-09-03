using FitLog.Application.DTOs.Workout;

namespace FitLog.Application.DTOs.Repost
{
    public class RepostResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string? UserProfilePhotoUrl { get; set; }
        public string? Note {  get; set; }
        public WorkoutResponseDto Workout { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
