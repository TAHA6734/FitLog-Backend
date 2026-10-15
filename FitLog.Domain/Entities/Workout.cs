using FitLog.Domain.Enums;
using Visus.Cuid;

namespace FitLog.Domain.Entities
{
    public class Workout
    {
        public string Id { get; set; } =  new Cuid2().ToString();
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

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
        public string? CustomStat { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        public ICollection<Like> Likes { get; set; } = new List<Like>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<WorkoutTag> WorkoutTags { get; set; } = new List<WorkoutTag>();
        public string? RouteCoordinates { get; set; }
        public double? ElevationGainMeters { get; set; }
    }
}
