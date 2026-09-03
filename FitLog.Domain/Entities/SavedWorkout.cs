using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class SavedWorkout
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public string WorkoutId { get; set; } = string.Empty;
    public Workout Workout { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
