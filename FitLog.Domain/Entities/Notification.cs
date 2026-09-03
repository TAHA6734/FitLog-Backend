using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class Notification
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public string Type { get; set; }=string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? WorkoutId { get; set; }
    public bool IsRead { get; set; }=false;
    public bool IsHandled { get; set; } = false;
    public int? MessageGroupCount {  get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? RelatedUserId { get; set; }
}
