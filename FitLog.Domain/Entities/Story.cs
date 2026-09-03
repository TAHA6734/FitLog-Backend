using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class Story
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public string MediaUrl { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty; // "image" | "video"
    public int DurationSeconds { get; set; } = 5;

    public string? TextContent { get; set; }
    public string? TextFontFamily { get; set; }
    public int? TextFontSize { get; set; }
    public string? TextColor { get; set; }
    public double? TextPositionXPercent { get; set; }
    public double? TextPositionYPercent { get; set; }

    public string? MusicUrl { get; set; }
    public double? MusicStartSeconds { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(24);
    public ICollection<StoryView> Views { get; set; } = new List<StoryView>();
}




