using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class StoryView
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string StoryId { get; set; } = string.Empty;
    public Story Story { get; set; } = null!;
    public string ViewerId { get; set; }=string.Empty;
    public User Viewer { get; set; } = null!;
    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
}
