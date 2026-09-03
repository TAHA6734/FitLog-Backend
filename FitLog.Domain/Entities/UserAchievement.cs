using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class UserAchievement
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public string AchievementKey { get; set; } = string.Empty;
    public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
}
