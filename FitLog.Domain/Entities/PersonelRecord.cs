using FitLog.Domain.Enums;
using Visus.Cuid;

namespace FitLog.Domain.Entities
{
    public class PersonalRecord
    {
        public string Id { get; set; } = new Cuid2().ToString();
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        public string WorkoutId { get; set; } = string.Empty;
        public Workout Workout { get; set; } = null!;

        public WorkoutType Type { get; set; } 
        public double Value { get; set; }
        public DateTime AchievedAt { get; set; } = DateTime.UtcNow;
    }
}
